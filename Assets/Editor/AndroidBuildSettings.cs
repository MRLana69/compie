using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Keeps the reconstructed project's Android build settings explicit in both
/// the editor and Unity Build Automation. Without this, the generated
/// PlayerSettings can contain no Android ABI even when ProjectSettings.asset
/// has been edited manually.
/// </summary>
[InitializeOnLoad]
internal static class AndroidBuildSettings
{
    static AndroidBuildSettings()
    {
        EnsureAndroidSettings();
    }

    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        EnsureAndroidSettings();
    }

    internal static void EnsureAndroidSettings()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            return;
        }

        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        AssetDatabase.SaveAssets();
    }

    internal sealed class Preprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform == BuildTarget.Android)
            {
                EnsureAndroidSettings();
            }
        }
    }
}
