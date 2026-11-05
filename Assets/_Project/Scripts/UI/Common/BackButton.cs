using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// The Android back button (the Input System reports it as Escape): closes whatever is on top. Each window registers what it does
// with its sorting order; on a press, the highest one that can act right now gets it. In a match with
// nothing open, it opens the in-match MENU.
public static class BackButton {
	private class Entry {
		public UnityEngine.Object owner;
		public int order;
		public Func<bool> canHandle;
		public Action handle;
	}

	private static readonly List<Entry> entries = new List<Entry>();

	// `owner` is the window's component; the entry goes away when it is destroyed.
	public static void Register(UnityEngine.Object owner, int order, Func<bool> canHandle, Action handle) {
		entries.Add(new Entry { owner = owner, order = order, canHandle = canHandle, handle = handle });
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Install() {
		entries.Clear(); // the editor keeps static values between Play sessions in this project
		GameObject go = new GameObject("BackButton");
		UnityEngine.Object.DontDestroyOnLoad(go);
		go.AddComponent<BackButtonListener>();
	}

	internal static void Press() {
		entries.RemoveAll(entry => entry.owner == null);

		Entry best = null;
		foreach (Entry entry in entries) {
			if ((best == null || entry.order > best.order) && entry.canHandle()) best = entry;
		}
		best?.handle();
	}
}

public class BackButtonListener : MonoBehaviour {
	private void Update() {
		Keyboard keyboard = Keyboard.current;
		if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) BackButton.Press();
	}
}
