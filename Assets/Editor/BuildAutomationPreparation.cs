#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Applies recovered Android defaults only where the reconstructed project has no usable value.
/// This is build setup, not a restoration of the original IL2CPP game logic.
/// </summary>
[InitializeOnLoad]
internal static class BuildAutomationPreparation
{
    private const string AndroidApplicationId = "com.DuoHeHuoShan.SubwaySurfMiami";
    private const string RecoveredProductName = "SubwaySurfMiami";
    private static readonly string[] RecoveredScenes =
    {
        "Assets/Scenes/level0.unity",
        "Assets/Scenes/level1.unity"
    };

    static BuildAutomationPreparation()
    {
        EditorApplication.delayCall += ApplyRecoveredAndroidDefaults;
    }

    [MenuItem("Build Automation/Apply Recovered Android Defaults")]
    private static void ApplyRecoveredAndroidDefaults()
    {
        bool changed = false;

        if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.Length == 0)
        {
            EditorBuildSettings.scenes = RecoveredScenes
                .Where(File.Exists)
                .Select(path => new EditorBuildSettingsScene(path, true))
                .ToArray();
            changed = EditorBuildSettings.scenes.Length > 0;
        }

        string applicationId = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);
        if (string.IsNullOrWhiteSpace(applicationId) || applicationId.StartsWith("com.DefaultCompany", StringComparison.OrdinalIgnoreCase))
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidApplicationId);
            changed = true;
        }

        if (string.IsNullOrWhiteSpace(PlayerSettings.productName) || PlayerSettings.productName == "New Unity Project")
        {
            PlayerSettings.productName = RecoveredProductName;
            changed = true;
        }

        if (string.IsNullOrWhiteSpace(PlayerSettings.bundleVersion) || PlayerSettings.bundleVersion == "0.1")
        {
            PlayerSettings.bundleVersion = "1.105.0";
            changed = true;
        }

        if (PlayerSettings.Android.bundleVersionCode < 1)
        {
            PlayerSettings.Android.bundleVersionCode = 1;
            changed = true;
        }

        if (PlayerSettings.defaultInterfaceOrientation == UIOrientation.AutoRotation)
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            changed = true;
        }

        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android) != ScriptingImplementation.IL2CPP)
        {
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            changed = true;
        }

        if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
        {
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            changed = true;
        }

        if (changed)
        {
            Debug.Log("[Build Automation preparation] Applied recovered Android build defaults. Review Android SDK, signing, scenes, and generated C# code before shipping.");
        }
    }
}
#endif
