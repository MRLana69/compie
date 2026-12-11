using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class StorageSizeLogging
{
	private static long _currentSize;

	private const string DATA_MAIN = "Data";

	private const string CACHE_MAIN = "Cache";

	private const string ASSETBUNDLES_MAIN = "AssetBundles";

	private static Dictionary<string, string> _androidProviderPathsDictionary;

	private static Dictionary<string, string> _iOSProviderPathsDictionary;

	private static string _userDataPath;

	private static string _userExternalDataPath;

	private static string _userCachePath;

	private static string _userTemporaryPath;

	private static string _assetBundlesPath;

	private const string STORAGE_SIZE_LOGGING_ENABLED_KEY = "storage_logging_enabled";

	private const bool DEFAULT_STORAGE_SIZE_LOGGING_SETTING = false;

	private static int _dataSize;

	private static int _cacheSize;

	private static int _assetBundlesSize;

	private static bool _hasFlurryLoggedInSession;

	private static List<int> _buckets;

	public static int DataSize => 0;

	public static int CacheSize => 0;

	public static int AssetBundlesSize => 0;

	private static bool _isStorageLoggingEnabled => false;

	public static bool HasFlurryLoggedInSession()
	{
		return false;
	}

	public static void RegisterStorageUsage()
	{
	}

	private static void InitDevicePaths()
	{
	}

	private static int LogOverallUsage(string generalLocation, List<string> paths)
	{
		return 0;
	}

	private static void LogProviderUsage(Dictionary<string, string> providerDictionary)
	{
	}

	private static string GetAppropiateBucketSize(long size)
	{
		return null;
	}

	private static void VerifyPathAndAddFileSizes(string directoryPath)
	{
	}

	private static void WalkDirectoryTree(DirectoryInfo directoryInfo)
	{
	}

	private static void Log(string msg, Object context = null)
	{
	}
}
