# Unity project recovery bundle — Unity Build Automation

The Unity project root is this repository root: `Assets/`, `Packages/`, and `ProjectSettings/`. Point Unity or Unity Build Automation directly at this root.

**Version clarification:** the original APK identifies itself as Unity `2020.3.30f1`, but the checked-in reconstructed project currently declares Unity `2022.3.62f3` in `ProjectSettings/ProjectVersion.txt`. The latest supplied UBA log also mounted Unity `2022.3.62f3`. Do not change the editor version to 2020.3 solely because that was the APK's runtime version; first test a controlled migration on a separate branch.

`Recovered_Analysis/` contains supplemental recovery material outside Unity's `Assets` folder: APK analysis, IL2CPP pseudocode, method/RVA manifests, unresolved-boundary lists, and recovery notes. Keep these analysis archives outside the Unity asset import path.

## Build and recovery limitations

This is a partial reconstruction from an APK, not the original Unity source tree. AssetRipper/Cpp2IL C# outputs preserve names, types and signatures but include stubs; the approximate ARM64 pseudocode is not compilable original C#. A successful player build would therefore not prove that the original gameplay logic has been restored.

A read-only missing-script diagnostic has been added at `Assets/Editor/RecoveryDiagnostics.cs`. In the Unity Editor, run **Tools → Recovery → Scan Missing Scripts**. It scans enabled build scenes and prefabs, writes `Library/RecoveryDiagnostics/missing-scripts-report.txt`, and does not delete or modify scene/prefab components. The same scan also runs as a non-blocking pre-build diagnostic and logs a summary.

See `Recovered_Analysis/Unity_Recovery_Extras/BUILD_AUTOMATION.md` for the current UBA log findings and next debugging steps.
