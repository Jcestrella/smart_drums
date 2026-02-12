using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public static class PostBuildiOS
{
    [PostProcessBuild(999)]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS)
            return;

        string plistPath = Path.Combine(path, "Info.plist");

        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);

        plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
        plist.root.SetString("NSBluetoothAlwaysUsageDescription","This game requires Bluetooth to pair MIDI instruments.");
        File.WriteAllText(plistPath,plist.WriteToString());

        //Add required .framework
        string projectPath=PBXProject.GetPBXProjectPath(path);
        PBXProject project=new PBXProject();
        project.ReadFromFile(projectPath);
        string targetGuid=project.GetUnityFrameworkTargetGuid();
        project.AddFrameworkToProject(targetGuid,"CoreAudioKit.framework",false);
        project.AddFrameworkToProject(targetGuid,"CoreMIDI.framework",false);
        project.WriteToFile(projectPath);
    }
}
