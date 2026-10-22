#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

public static class IOSPostBuild
{
    [PostProcessBuild]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;

        string plistPath = Path.Combine(path, "Info.plist");
        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);

        // Required so iOS shows the Local Network prompt for LAN multiplayer.
        plist.root.SetString("NSLocalNetworkUsageDescription",
            "Astro Clash uses the local network for multiplayer games.");

        plist.WriteToFile(plistPath);
    }
}
#endif
