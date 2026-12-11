using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Non-destructive diagnostics for the AssetRipper-reconstructed project.
/// Finds missing MonoBehaviour components in build scenes and prefabs.
/// It reports findings but never deletes components or changes project assets.
/// </summary>
internal static class RecoveryDiagnostics
{
    private const string ReportPath = "Library/RecoveryDiagnostics/missing-scripts-report.txt";

    private sealed class ScanResult
    {
        public readonly List<string> Findings = new List<string>();
        public int PrefabsScanned;
        public int ScenesScanned;
        public int MissingComponentCount;
        public int Errors;
    }

    [MenuItem("Tools/Recovery/Scan Missing Scripts")]
    private static void ScanFromMenu()
    {
        ScanResult result = ScanProject();
        string report = WriteReport(result);
        Debug.Log("Recovery diagnostics finished. Missing components: " +
                  result.MissingComponentCount + ". Report: " + report);
    }

    /// <summary>
    /// Optional batch-mode entry point:
    /// -executeMethod RecoveryDiagnostics.RunFromCommandLine
    /// </summary>
    public static void RunFromCommandLine()
    {
        ScanResult result = ScanProject();
        string report = WriteReport(result);
        if (result.Errors > 0)
            Debug.LogError("Recovery diagnostics completed with " + result.Errors +
                           " scan errors. Report: " + report);
        else if (result.MissingComponentCount > 0)
            Debug.LogWarning("Recovery diagnostics found " + result.MissingComponentCount +
                             " missing MonoBehaviour component(s). Report: " + report);
        else
            Debug.Log("Recovery diagnostics found no missing MonoBehaviour components. Report: " + report);
    }

    internal static ScanResult ScanProject()
    {
        ScanResult result = new ScanResult();

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", StringComparison.Ordinal))
                continue;

            GameObject root = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(path);
                if (root != null)
                {
                    result.PrefabsScanned++;
                    InspectHierarchy(root, path, result);
                }
            }
            catch (Exception exception)
            {
                result.Errors++;
                result.Findings.Add("SCAN ERROR (prefab): " + path + " :: " + exception.Message);
            }
            finally
            {
                if (root != null)
                    PrefabUtility.UnloadPrefabContents(root);
            }
        }

        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (!buildScene.enabled)
                continue;

            string path = buildScene.path;
            if (!File.Exists(path))
            {
                result.Errors++;
                result.Findings.Add("MISSING BUILD SCENE FILE: " + path + " (GUID " + buildScene.guid + ")");
                continue;
            }

            string resolvedPath = AssetDatabase.GUIDToAssetPath(buildScene.guid);
            if (!string.IsNullOrEmpty(resolvedPath) &&
                !string.Equals(resolvedPath, path, StringComparison.Ordinal))
            {
                result.Findings.Add("SCENE GUID/PATH MISMATCH: " + path +
                                    " resolves to " + resolvedPath + " (GUID " + buildScene.guid + ")");
            }

            Scene scene = SceneManager.GetSceneByPath(path);
            bool openedHere = !scene.IsValid() || !scene.isLoaded;
            try
            {
                if (openedHere)
                    scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);

                if (!scene.IsValid() || !scene.isLoaded)
                {
                    result.Errors++;
                    result.Findings.Add("COULD NOT OPEN BUILD SCENE: " + path);
                    continue;
                }

                result.ScenesScanned++;
                foreach (GameObject root in scene.GetRootGameObjects())
                    InspectHierarchy(root, path, result);
            }
            catch (Exception exception)
            {
                result.Errors++;
                result.Findings.Add("SCAN ERROR (scene): " + path + " :: " + exception.Message);
            }
            finally
            {
                if (openedHere && scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        return result;
    }

    private static void InspectHierarchy(GameObject root, string assetPath, ScanResult result)
    {
        Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
        foreach (Transform item in transforms)
        {
            int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject);
            if (missing <= 0)
                continue;

            result.MissingComponentCount += missing;
            result.Findings.Add("MISSING MONOBEHAVIOUR x" + missing + ": " +
                                assetPath + " :: " + GetHierarchyPath(item));
        }
    }

    private static string GetHierarchyPath(Transform item)
    {
        string path = item.name;
        while (item.parent != null)
        {
            item = item.parent;
            path = item.name + "/" + path;
        }
        return path;
    }

    private static string WriteReport(ScanResult result)
    {
        string directory = Path.GetDirectoryName(ReportPath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        StringBuilder report = new StringBuilder();
        report.AppendLine("Unity recovery diagnostics");
        report.AppendLine("Generated: " + DateTime.UtcNow.ToString("u"));
        report.AppendLine("Unity version: " + Application.unityVersion);
        report.AppendLine("Active build target: " + EditorUserBuildSettings.activeBuildTarget);
        report.AppendLine("Build scenes scanned: " + result.ScenesScanned);
        report.AppendLine("Prefabs scanned: " + result.PrefabsScanned);
        report.AppendLine("Missing MonoBehaviour components: " + result.MissingComponentCount);
        report.AppendLine("Scan errors: " + result.Errors);
        report.AppendLine();
        report.AppendLine("Findings:");
        if (result.Findings.Count == 0)
            report.AppendLine("None.");
        else
            foreach (string finding in result.Findings)
                report.AppendLine(finding);

        File.WriteAllText(ReportPath, report.ToString(), Encoding.UTF8);
        return ReportPath;
    }
}

/// <summary>
/// Runs the read-only scan before Android builds and writes the report into Library.
/// Findings are warnings only; this does not silently modify scenes or prefabs.
/// </summary>
internal sealed class RecoveryDiagnosticsBuildPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder { get { return -900; } }

    public void OnPreprocessBuild(BuildReport report)
    {
        RecoveryDiagnostics.RunFromCommandLine();
    }
}
