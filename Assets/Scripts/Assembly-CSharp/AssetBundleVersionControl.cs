using System;
using System.Collections.Generic;
using Kiloo.Common.Utility;
using SYBO.Subway.Info;

public class AssetBundleVersionControl
{
	private const string VERSION_INFO_SAVE_PATH = "AssetBundleVersion";

	private const string VERSION_INFO_FILE_NAME = "AssetBundleVersionInfo";

	private const string ASSET_BUNDLE_MANIFESTS_RESOURCES_PATH = "AssetBundleManifests/";

	public const string DOWNLOADABLE_BUNDLE_DATA_FILENAME = "DownloadableAssetBundlesManifest";

	public const string SHIPPED_BUNDLE_DATA_FILENAME = "ShippedAssetBundlesManifest";

	private const string DEBUG_TAG = "[AssetBundleVersionControl]: ";

	private const string ONLINE_SETTINGS_BUNDLES_VERSION_KEY = "asset_bundles_version";

	private const string ONLINE_SETTINGS_UPDATED_ASSET_BUNDLES = "updated_bundles_list";

	private const char UPDATED_BUNDLE_SEPARATOR = ';';

	private const char UPDATED_BUNDLE_VALUE_SEPARATOR = ':';

	private const string MANIFESTS_IOS_FOLDER = "ios";

	private const string MANIFESTS_ANDROID_FOLDER = "android";

	private const string MANIFESTS_EDITOR_FOLDER = "editor";

	private const string MANIFESTS_DEAULT_FOLDER = "editor";

	private static int DEFAULT_BUNDLES_VERSION;

	private static readonly IJsonSerializer _jsonConverter;

	private bool _initialized;

	private string _versionInfoFilePath;

	private Dictionary<string, int> _availableBundlesData;

	private Dictionary<string, int> _shippedBundlesData;

	private Dictionary<string, int> _downloadableBundlesData;

	private Dictionary<string, int> _neededBundles;

	public Action OnDownloadableAssetBundlesUpdated;

	private static AssetBundleVersionControl _instance;

	public static AssetBundleVersionControl Instance
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	private AssetBundleVersionControl()
	{
	}

	public void Initialize()
	{
	}

	private static string GetVersionInfoFilePath()
	{
		return null;
	}

	private bool IsFreshInstall(string lastSeenVersion)
	{
		return false;
	}

	private bool HasAppBeenUpdated(string lastSeenVersion)
	{
		return false;
	}

	private void OnOnlineSettingsDownloaded()
	{
	}

	private Dictionary<string, int> ParseUpdatedBundles(string serializedUpdatedBundles)
	{
		return null;
	}

	private void CreateAvailableBundlesVersionInfo(Dictionary<string, int> shippedData, Dictionary<string, int> downloadableData)
	{
	}

	private void InitializeNeededBundles()
	{
	}

	private void AddNeededBundles(Dictionary<string, int> neededBundles, Characters.CharacterId character)
	{
	}

	public Dictionary<string, int> GetNeededBundles()
	{
		return null;
	}

	public int GetLatestVersionForBundle(string bundleName)
	{
		return 0;
	}

	public int GetAvailableShippedVersionForBundle(string bundleName)
	{
		return 0;
	}

	public bool IsBundleVersionShipped(string bundleName, int version)
	{
		return false;
	}

	public int GetCurrentlyAvailableBundleVersion()
	{
		return 0;
	}

	private Dictionary<string, int> ReadAssetBundleManifest(bool downloadables)
	{
		return null;
	}

	private string GetManifestPath(string filename)
	{
		return null;
	}

	private void LoadAvailableBundlesData()
	{
	}

	private void SaveAvailableBundlesData()
	{
	}

	private void DeleteAvailableBundlesData()
	{
	}

	private void Log(string msg)
	{
	}

	private void LogWarning(string msg)
	{
	}

	private void LogError(string msg)
	{
	}
}
