using UnityEditor;
using UnityEngine;
using System.Reflection;

[CustomEditor(typeof(MonoBehaviour), true)]
public class ButtonEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var methods = target.GetType()
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        foreach (var method in methods)
        {
            var attr = method.GetCustomAttribute<ButtonAttribute>();
            if (attr != null)
            {
                string label = string.IsNullOrEmpty(attr.Label)
                    ? method.Name
                    : attr.Label;

                GUILayout.Space(6);

                if (GUILayout.Button(label))
                {
                    method.Invoke(target, null);
                }
            }
        }
    }
}
