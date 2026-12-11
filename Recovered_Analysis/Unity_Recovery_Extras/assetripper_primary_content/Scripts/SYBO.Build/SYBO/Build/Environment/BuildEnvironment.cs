using System;
using System.Collections.Generic;
using SYBO.Build.Signing;
using UnityEngine;

namespace SYBO.Build.Environment;

[Serializable]
public class BuildEnvironment : BaseEnvironment
{
	public const string DefaultProductName = "SYBO Template Game";

	public const string DefaultApplicationIdentifier = "com.sybogames.templateGame";

	public const string DefaultAppleProvisioningProfile = "Sybo Template Game";

	public const string DefaultXCodeVersion = "LATEST";

	public const string BuildEnvironmentIdDefault = "enterprise";

	public const string BuildEnvironmentIdEnterprise = "enterprise";

	public const string BuildEnvironmentIdAdHoc = "adhoc";

	public const string BuildEnvironmentIdStore = "store";

	public const int BuildEnvironmentPriorityEnterprise = 10;

	public const int BuildEnvironmentPriorityAdHoc = 20;

	public const int BuildEnvironmentPriorityStore = 30;

	public const string BuildEnvironmentScriptingDefineEnterprise = "BUILD_ENTERPRISE";

	public const string BuildEnvironmentScriptingDefineAdHoc = "BUILD_ADHOC";

	public const string BuildEnvironmentScriptingDefineStore = "BUILD_STORE";

	[SerializeField]
	private string clientEnvironment;

	[SerializeField]
	private AndroidSigning androidSigning;

	[SerializeField]
	private IOSSigning iosSigning;

	[SerializeField]
	private string xcodeVersion;

	[SerializeField]
	private string amazonApplicationIdentifier;

	[SerializeField]
	private string androidApplicationIdentifier;

	[SerializeField]
	private string iosApplicationIdentifier;

	[SerializeField]
	private string tvosApplicationIdentifier;

	[SerializeField]
	private string macosApplicationIdentifier;

	[SerializeField]
	private string iosProvisioningProfileName;

	[SerializeField]
	private string tvosProvisioningProfileName;

	[SerializeField]
	private string macosProvisioningProfileName;

	[SerializeField]
	private string productName;

	[SerializeField]
	private bool enableAndroidSymbolsGeneration;

	private ClientEnvironment _loadedEnvironment;

	public string ClientEnvironmentId => null;

	public ClientEnvironment ClientEnvironment
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AndroidSigning AndroidSigning => default;

	public IOSSigning IOSSigning
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string XCodeVersion => null;

	public string IOSApplicationIdentifier => null;

	public string TVOSApplicationIdentifier => null;

	public string MACOSApplicationIdentifier => null;

	public string IOSProvisioningProfileName => null;

	public string TVOSProvisioningProfileName => null;

	public string MACOSProvisioningProfileName => null;

	public string AndroidApplicationIdentifier => null;

	public string AmazonApplicationIdentifier => null;

	public string ProductName => null;

	public bool EnableAndroidSymbolsGeneration => false;

	public string ScriptingDefineString => null;

	public BuildEnvironment()
		: base(null, 0, null)
	{
	}

	public BuildEnvironment(string id, ClientEnvironment clientEnvironment, AndroidSigning androidSigning, IOSSigning iosSigning, string xCodeVersion, string productName, string iosApplicationIdentifier, string tvosApplicationIdentifier, string macosApplicationIdentifier, string androidApplicationIdentifier, string amazonApplicationIdentifier, string iosProvisioningProfileName, string tvosProvisioningProfileName, string macosProvisioningProfileName, int priority, string environmentScriptingDefine, bool builtInEnvironment = false, bool enableAndroidSymbolsGeneration = false)
		: base(null, 0, null)
	{
	}

	public static BuildEnvironment CreateEnterpriseEnvironment(ClientEnvironment clientEnvironment)
	{
		return null;
	}

	public static BuildEnvironment CreateAdHocEnvironment(ClientEnvironment clientEnvironment)
	{
		return null;
	}

	public static BuildEnvironment CreateStoreEnvironment(ClientEnvironment clientEnvironment)
	{
		return null;
	}

	public List<string> AllScriptingDefines()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public void TryMatchClientEnvironmentId(ClientEnvironment env)
	{
	}
}
