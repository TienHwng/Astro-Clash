using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

// READY on the result screen: players who are not the host tell the host they want to play again, and
// everyone sees how many are waiting. Uses two named messages of its own; nothing else on the network
// changes. Cleared whenever a new match or round starts. MatchManager adds this.
public class RematchVotes : MonoBehaviour {
	private const string ReadyMessageName = "AstroClash.RematchReady";
	private const string CountMessageName = "AstroClash.RematchCount";

	// Players (not counting the host) who pressed READY, and how many could have.
	public static int ReadyCount { get; private set; }
	public static int Total { get; private set; }
	public static bool LocalReady { get; private set; }

	private static RematchVotes instance;
	private readonly HashSet<ulong> ready = new HashSet<ulong>();
	private CustomMessagingManager registered;

	public static void SendReady() {
		NetworkManager nm = NetworkManager.Singleton;
		if (instance == null || nm == null || !nm.IsConnectedClient || nm.IsServer || LocalReady) return;
		instance.EnsureRegistered(nm);

		LocalReady = true;
		using FastBufferWriter writer = new FastBufferWriter(1, Allocator.Temp);
		writer.WriteValueSafe((byte)1);
		nm.CustomMessagingManager.SendNamedMessage(ReadyMessageName, NetworkManager.ServerClientId, writer);
	}

	private void Awake() {
		instance = this;
		Clear();
	}

	private void OnEnable() {
		MatchManager.StateChanged += OnStateChanged;
	}

	private void OnDisable() {
		MatchManager.StateChanged -= OnStateChanged;
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
		if (registered != null && NetworkManager.Singleton != null && NetworkManager.Singleton.CustomMessagingManager == registered) {
			registered.UnregisterNamedMessageHandler(ReadyMessageName);
			registered.UnregisterNamedMessageHandler(CountMessageName);
		}
	}

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm != null && nm.IsListening) EnsureRegistered(nm);

		// Host: keep the total right when players leave while the results are up.
		if (nm != null && nm.IsServer && nm.IsListening) {
			int total = Mathf.Max(0, nm.ConnectedClientsIds.Count - 1);
			ready.RemoveWhere(id => !nm.ConnectedClients.ContainsKey(id));
			if (total != Total || ready.Count != ReadyCount) Broadcast(nm, total);
		}
	}

	private void OnStateChanged(MatchSnapshot snapshot) {
		if (snapshot.phase == MatchPhase.Playing) Clear();
	}

	private void Clear() {
		ready.Clear();
		ReadyCount = 0;
		LocalReady = false;
	}

	// CustomMessagingManager only exists after the network has started, so register lazily.
	private void EnsureRegistered(NetworkManager nm) {
		if (nm.CustomMessagingManager == null || nm.CustomMessagingManager == registered) return;
		nm.CustomMessagingManager.RegisterNamedMessageHandler(ReadyMessageName, OnReady);
		nm.CustomMessagingManager.RegisterNamedMessageHandler(CountMessageName, OnCount);
		registered = nm.CustomMessagingManager;
	}

	private void OnReady(ulong senderId, FastBufferReader reader) {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsServer) return;
		ready.Add(senderId);
		Broadcast(nm, Mathf.Max(0, nm.ConnectedClientsIds.Count - 1));
	}

	private void Broadcast(NetworkManager nm, int total) {
		Total = total;
		ReadyCount = Mathf.Min(ready.Count, total);
		if (nm.CustomMessagingManager == null) return;
		using FastBufferWriter writer = new FastBufferWriter(2, Allocator.Temp);
		writer.WriteValueSafe((byte)Mathf.Min(ReadyCount, 255));
		writer.WriteValueSafe((byte)Mathf.Min(Total, 255));
		nm.CustomMessagingManager.SendNamedMessageToAll(CountMessageName, writer);
	}

	private void OnCount(ulong senderId, FastBufferReader reader) {
		if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer) return;
		reader.ReadValueSafe(out byte count);
		reader.ReadValueSafe(out byte total);
		ReadyCount = count;
		Total = total;
	}
}
