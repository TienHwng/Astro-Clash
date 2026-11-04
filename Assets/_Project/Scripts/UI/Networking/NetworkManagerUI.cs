using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;

public class NetworkManagerUI : MonoBehaviour
{
	[Title("Modules")]
	[SerializeField] private Button hostBtn;
	[SerializeField] private Button clientBtn;
	[SerializeField] private TMP_InputField ipInput;
	[SerializeField] private TMP_InputField portInput;
	[SerializeField] private Button joinBtn;
	[SerializeField] private Button exitBtn;

	private void Awake()
	{
		// Host button click listener read ipInput and portInput and host the game with those values
		hostBtn.onClick.AddListener(() =>
		{
			UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
			if (transport == null) return;

			string ip = ipInput.text;
			if (!string.IsNullOrEmpty(ip))
				transport.ConnectionData.Address = ip;
			if (int.TryParse(portInput.text, out int port))
				transport.ConnectionData.Port = (ushort)port;

			NetworkManager.Singleton.StartHost();
		});

		clientBtn.onClick.AddListener(() => { NetworkManager.Singleton.StartClient(); });

		joinBtn.onClick.AddListener(() =>
		{
			UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
			if (transport == null) return;

			string ip = ipInput.text;
			if (!string.IsNullOrEmpty(ip))
				transport.ConnectionData.Address = ip;
			if (int.TryParse(portInput.text, out int port))
				transport.ConnectionData.Port = (ushort)port;

			NetworkManager.Singleton.StartClient();
		});

		exitBtn.onClick.AddListener(() =>
		{
			NetworkManager.Singleton.Shutdown();
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#endif
			Application.Quit();
		});
	}
}
