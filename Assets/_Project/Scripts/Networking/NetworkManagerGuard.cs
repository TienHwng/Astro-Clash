using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

// Every scene carries its own NetworkManager so it can be played on its own in the editor. When a scene is reached
// from the lobby, the lobby's NetworkManager is already running the session, so the scene's copy is removed.
public static class NetworkManagerGuard {
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
		// The first scene was loaded before this ran, so apply the settings to it now.
		OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
	}

	// FR-24 / NFR-04: a lost host is noticed within 5 s (Unity Transport's default is 30 s). Set in code on every
	// scene load, so it holds for LAN, Relay and Practice whichever scene's NetworkManager is in use.
	public const int DisconnectTimeoutMs = 5000;

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		NetworkManager main = NetworkManager.Singleton;
		if (main == null) return;

		UnityTransport transport = main.GetComponent<UnityTransport>();
		if (transport != null && transport.DisconnectTimeoutMS != DisconnectTimeoutMs) transport.DisconnectTimeoutMS = DisconnectTimeoutMs;

		foreach (NetworkManager other in Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None)) {
			if (other != main) Object.Destroy(other.gameObject);
		}
	}
}
