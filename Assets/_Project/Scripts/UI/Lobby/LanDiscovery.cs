using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

// Finds LAN rooms on the same Wi-Fi, so nobody has to type an IP address.
// A device in the LAN PLAY window sends a small UDP "who is hosting?" packet to every address of its local
// /24 network(s); a device hosting a LAN room answers with its room (host name, players, bots, match
// settings). Unicast is used rather than broadcast because iOS only allows broadcast with a special Apple
// entitlement; unicast needs just the Local Network permission the game already asks for.
// This is separate from Netcode: it only finds the host, then the normal JOIN connects to it.
public class LanDiscovery : MonoBehaviour {
	public const int Port = 47777;
	private const string Probe = "ASTRO_CLASH_FIND_1";
	private const string ReplyPrefix = "ASTRO_CLASH_ROOM_1|";
	private const float ScanInterval = 2.5f;
	private const float RoomTimeout = 7f; // a room that stops answering drops off the list
	private const int MaxNetworks = 3;

	public struct Room {
		public string ip;
		public ushort port;
		public string host;
		public int players;
		public int bots;
		public string summary;
		public float seenAt;
	}

	private static LanDiscovery runner;

	// Client side: the rooms found so far, and a counter that changes whenever the list does.
	public static readonly List<Room> Rooms = new List<Room>();
	public static int Version { get; private set; }

	private Socket hostSocket;
	private Func<string> describeRoom; // host: "name|players|bots|summary|port"
	private Socket scanSocket;
	private float nextScanAt;
	private readonly byte[] buffer = new byte[2048];

	// ---- Host --------------------------------------------------------------------------------------------------

	// `describe` returns the room text sent to whoever asks: name|players|bots|summary|port.
	public static void StartAnswering(Func<string> describe) {
		LanDiscovery d = Runner();
		d.describeRoom = describe;
		if (d.hostSocket != null) return;
		try {
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
			socket.Bind(new IPEndPoint(IPAddress.Any, Port));
			socket.Blocking = false;
			d.hostSocket = socket;
		} catch (Exception e) {
			Debug.LogWarning($"[LAN] Could not open the room finder port {Port}: {e.Message}");
		}
	}

	public static void StopAnswering() {
		if (runner == null) return;
		runner.describeRoom = null;
		Close(ref runner.hostSocket);
	}

	// ---- Client ------------------------------------------------------------------------------------------------

	public static void StartScanning() {
		LanDiscovery d = Runner();
		if (d.scanSocket != null) return;
		try {
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.Bind(new IPEndPoint(IPAddress.Any, 0));
			socket.Blocking = false;
			try {
				socket.EnableBroadcast = true;
			} catch (Exception) {
				// Not allowed here (iOS without the multicast entitlement); unicast still works.
			}
			d.scanSocket = socket;
			d.nextScanAt = 0f;
		} catch (Exception e) {
			Debug.LogWarning($"[LAN] Could not start looking for rooms: {e.Message}");
		}
	}

	public static void StopScanning() {
		if (runner == null) return;
		Close(ref runner.scanSocket);
		Rooms.Clear();
		Version++;
	}

	// ---- Pump --------------------------------------------------------------------------------------------------

	private static LanDiscovery Runner() {
		if (runner != null) return runner;
		GameObject go = new GameObject("LanDiscovery");
		DontDestroyOnLoad(go);
		runner = go.AddComponent<LanDiscovery>();
		return runner;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		runner = null; // the editor keeps static values between Play sessions in this project
		Rooms.Clear();
		Version = 0;
	}

	private void OnDestroy() {
		Close(ref hostSocket);
		Close(ref scanSocket);
		if (runner == this) runner = null;
	}

	private static void Close(ref Socket socket) {
		if (socket == null) return;
		try {
			socket.Close();
		} catch (Exception) {
			// Already closed.
		}
		socket = null;
	}

	private void Update() {
		AnswerProbes();
		if (scanSocket == null) return;

		if (Time.unscaledTime >= nextScanAt) {
			nextScanAt = Time.unscaledTime + ScanInterval;
			SendProbes();
		}
		ReadReplies();

		int removed = Rooms.RemoveAll(room => Time.unscaledTime - room.seenAt > RoomTimeout);
		if (removed > 0) Version++;
	}

	private void AnswerProbes() {
		if (hostSocket == null || describeRoom == null) return;
		try {
			while (hostSocket.Available > 0) {
				EndPoint from = new IPEndPoint(IPAddress.Any, 0);
				int length = hostSocket.ReceiveFrom(buffer, ref from);
				if (Encoding.UTF8.GetString(buffer, 0, length) != Probe) continue;
				byte[] reply = Encoding.UTF8.GetBytes(ReplyPrefix + describeRoom());
				hostSocket.SendTo(reply, from);
			}
		} catch (SocketException) {
			// A stray packet or a closed socket; try again next frame.
		}
	}

	// Every address of each local /24 network, plus this device (another app on the same computer) and the
	// broadcast addresses where they are allowed.
	private void SendProbes() {
		byte[] probe = Encoding.UTF8.GetBytes(Probe);
		Send(probe, IPAddress.Loopback);
		Send(probe, IPAddress.Broadcast);
		foreach (byte[] mine in LocalAddresses()) {
			for (int last = 1; last <= 255; last++) {
				Send(probe, new IPAddress(new[] { mine[0], mine[1], mine[2], (byte)last }));
			}
		}
	}

	private void Send(byte[] data, IPAddress address) {
		try {
			scanSocket.SendTo(data, new IPEndPoint(address, Port));
		} catch (SocketException) {
			// Unreachable or not allowed; the other addresses still get the probe.
		}
	}

	private void ReadReplies() {
		try {
			while (scanSocket != null && scanSocket.Available > 0) {
				EndPoint from = new IPEndPoint(IPAddress.Any, 0);
				int length = scanSocket.ReceiveFrom(buffer, ref from);
				string text = Encoding.UTF8.GetString(buffer, 0, length);
				if (!text.StartsWith(ReplyPrefix)) continue;
				AddRoom(((IPEndPoint)from).Address, text.Substring(ReplyPrefix.Length));
			}
		} catch (SocketException) {
			// Try again next frame.
		}
	}

	private static void AddRoom(IPAddress address, string description) {
		string[] parts = description.Split('|');
		if (parts.Length < 5) return;

		// A reply over loopback means the host is this computer; join it through loopback too.
		string ip = address.ToString();
		Room room = new Room {
			ip = ip,
			host = parts[0],
			players = int.TryParse(parts[1], out int players) ? players : 1,
			bots = int.TryParse(parts[2], out int bots) ? bots : 0,
			summary = parts[3],
			port = ushort.TryParse(parts[4], out ushort port) ? port : GameMenu.DefaultPort,
			seenAt = Time.unscaledTime
		};

		// A host on this same computer answers twice (loopback and Wi-Fi): keep one entry for it.
		for (int i = 0; i < Rooms.Count; i++) {
			bool sameHostTwice = (IPAddress.IsLoopback(address) || Rooms[i].ip == IPAddress.Loopback.ToString())
				&& Rooms[i].host == room.host && Rooms[i].port == room.port;
			if (Rooms[i].ip == ip || sameHostTwice) {
				bool changed = Rooms[i].players != room.players || Rooms[i].bots != room.bots || Rooms[i].summary != room.summary;
				if (Rooms[i].ip != ip && IPAddress.IsLoopback(address)) room.ip = Rooms[i].ip; // prefer the network address
				Rooms[i] = room;
				if (changed) Version++;
				return;
			}
		}
		Rooms.Add(room);
		Version++;
	}

	// The IPv4 addresses of this device's working network interfaces (no loopback, no self-assigned 169.254.x).
	private static List<byte[]> LocalAddresses() {
		List<byte[]> result = new List<byte[]>();
		try {
			foreach (NetworkInterface network in NetworkInterface.GetAllNetworkInterfaces()) {
				if (network.OperationalStatus != OperationalStatus.Up) continue;
				if (network.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
				foreach (UnicastIPAddressInformation info in network.GetIPProperties().UnicastAddresses) {
					if (info.Address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(info.Address)) continue;
					byte[] bytes = info.Address.GetAddressBytes();
					if (bytes[0] == 169 && bytes[1] == 254) continue;
					if (result.Exists(b => b[0] == bytes[0] && b[1] == bytes[1] && b[2] == bytes[2])) continue;
					result.Add(bytes);
					if (result.Count >= MaxNetworks) return result;
				}
			}
		} catch (Exception) {
			// Some platforms do not allow listing network interfaces; loopback and broadcast are still tried.
		}
		return result;
	}
}
