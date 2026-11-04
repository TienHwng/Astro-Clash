using System;
using UnityEditor;
using UnityEngine;
using System.Reflection;

[CustomEditor(typeof(MonoBehaviour), true)]
public class ButtonEditor : Editor {
	public override void OnInspectorGUI() {
		// Unity can briefly keep an editor alive while its target is being destroyed/reloaded.
		if (target == null) {
			return;
		}

		foreach (var inspectedTarget in targets) {
			if (inspectedTarget == null) {
				return;
			}
		}

		try {
			DrawDefaultInspector();
		} catch (Exception ex) when (ex.GetType().Name == "SerializedObjectNotCreatableException") {
			return;
		}

		var methods = target.GetType()
			.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		foreach (var method in methods) {
			var attr = method.GetCustomAttribute<ButtonAttribute>();
			if (attr != null) {
				string label = string.IsNullOrEmpty(attr.Label)
					? method.Name
					: attr.Label;

				GUILayout.Space(6);

				if (GUILayout.Button(label)) {
					method.Invoke(target, null);
				}
			}
		}
	}
}
