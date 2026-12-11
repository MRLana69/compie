using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Build.Environment;

[Serializable]
public class ClientEnvironment : BaseEnvironment
{
	public enum iOSArchitectureEnum
	{
		None = 0,
		ARM64 = 1,
		Universal = 2
	}

	public const string ClientEnvironmentIdDefault = "development";

	public const string ClientEnvironmentIdDevelopment = "development";

	public const string ClientEnvironmentIdPreRelease = "prerelease";

	public const string ClientEnvironmentIdRelease = "release";

	public const string ClientEnvironmentScriptingDefineDevelopment = "CLIENT_DEVELOPMENT";

	public const string ClientEnvironmentScriptingDefinePreRelease = "CLIENT_PRERELEASE";

	public const string ClientEnvironmentScriptingDefineRelease = "CLIENT_RELEASE";

	public const int ClientEnvironmentPriorityDevelopment = 10;

	public const int ClientEnvironmentPriorityPreRelease = 20;

	public const int ClientEnvironmentPriorityRelease = 30;

	[SerializeField]
	private iOSArchitectureEnum iOSArchitecture;

	[SerializeField]
	private ScriptingImplementationType scriptingImplementation;

	[SerializeField]
	private bool showDebugMenu;

	[SerializeField]
	private bool showDebugLabels;

	[SerializeField]
	private bool scriptDebugging;

	[SerializeField]
	private bool waitForManagedDebugger;

	[SerializeField]
	private bool developmentModeEnabled;

	[SerializeField]
	private CompressionType compression;

	[SerializeField]
	private List<string> additionalScriptingDefines;

	[SerializeField]
	private AndroidMinificationType androidMinification;

	public iOSArchitectureEnum IOSArchitecture => iOSArchitectureEnum.None;

	public bool ShowDebugMenu => false;

	public bool ShowDebugLabels => false;

	public bool ScriptDebugging => false;

	public bool WaitForManagedDebugger => false;

	public bool DevelopmentModeEnabled => false;

	public CompressionType Compression => default;

	public ScriptingImplementationType ScriptingImplementation => default;

	public ReadOnlyCollection<string> AdditionalScriptingDefines => null;

	public AndroidMinificationType AndroidMinification => default;

	public ClientEnvironment()
		: base(null, 0, null)
	{
	}

	public ClientEnvironment(string id, int priority, string environmentScriptingDefine)
		: base(null, 0, null)
	{
	}

	private ClientEnvironment(string id, int priority, string environmentScriptingDefine, bool builtInEnvironment)
		: base(null, 0, null)
	{
	}

	public ClientEnvironment(string id, iOSArchitectureEnum iOSArchitecture, ScriptingImplementationType scriptingImplementation, bool showDebugMenu, bool showDebugLabels, bool scriptDebugging, bool waitForManagedDebugger, bool developmentModeEnabled, CompressionType compression, string environmentScriptingDefine, List<string> additionalScriptingDefines, AndroidMinificationType androidMinification, int priority, bool builtinEnvironment = false)
		: base(null, 0, null)
	{
	}

	public List<string> AllScriptingDefines()
	{
		return null;
	}

	public static ClientEnvironment CreateDevelopmentEnvironment()
	{
		return null;
	}

	public static ClientEnvironment CreatePreReleaseEnvironment()
	{
		return null;
	}

	public static ClientEnvironment CreateReleaseEnvironment()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
