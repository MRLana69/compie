# Unity project recovery bundle — Unity Build Automation

The Unity project is at this archive root: `Assets/`, `Packages/`, and `ProjectSettings/`. Extract this archive and point Unity or Unity Build Automation at this root folder. The recovered project targets Unity 2020.3.30f1 (see `ProjectSettings/ProjectVersion.txt`).

`Recovered_Analysis/` contains supplemental recovery material outside Unity's `Assets` folder: the full APK-analysis package is preserved as `APK_Analysis.zip`; the IL2CPP native pseudocode, method/RVA manifest, unresolved-boundary list, scripts and log are in `IL2CPP_Pseudocode/`; other AssetRipper outputs and build notes are in `Unity_Recovery_Extras/`. The APK analysis archive is nested intentionally so Unity does not import the decoded APK files as game assets; extract it separately only if you need to inspect those files.

Important limitation: this is a partial reconstruction from an APK, not the original Unity source tree. AssetRipper/Cpp2IL C# outputs include stubs, and the IL2CPP file is approximate ARM64 pseudocode, not compilable original C#. The bundle is organized as a Unity project, but a successful Unity Build Automation build is not guaranteed; missing source logic, dependencies or project settings may still require manual repair.
