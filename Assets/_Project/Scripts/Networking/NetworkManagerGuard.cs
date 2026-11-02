using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

// Every scene carries its own NetworkManager so it can be played on its own in the editor. When a scene is reached
// from the lobby, the lobby's NetworkManager is already running the session, so the scene's copy is removed.
public static class NetworkManagerGuard {
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		NetworkManager main = NetworkManager.Singleton;
		if (main == null) return;

		foreach (NetworkManager other in Object.FindObjectsByType<NetworkManager>(FindObjectsSortMode.None)) {
			if (other != main) Object.Destroy(other.gameObject);
		}
	}
}
