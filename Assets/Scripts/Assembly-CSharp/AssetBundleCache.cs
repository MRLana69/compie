using System.Collections.Generic;
using UnityEngine;

public static class AssetBundleCache
{
	private enum CachingAction
	{
		Add = 0,
		Remove = 1,
		ClearCache = 2
	}

	private static readonly string ASSET_BUNDLE_CACHE_PATH;

	private const string CACHED_VERSION_INFO_FILE_NAME = "CachedBundlesVersionInfo";

	private const string DEBUG_TAG = "[AssetBundleCache]: ";

	private static Dictionary<string, int> _cachedBundlesVersionInfo;

	private static bool _isPerformingBulkCaching;

	public static void Initialize()
	{
	}

	public static bool CacheAssetBundle(string bundleName, int version, byte[] bytes)
	{
		return false;
	}

	public static bool CacheEditorBundle(string bundleName, int version, string bundlePath)
	{
		return false;
	}

	public static void StartBulkCaching()
	{
	}

	public static void EndBulkCaching()
	{
	}

	private static void RecordCachingInfo(string bundleName, int version, CachingAction action)
	{
	}

	public static AssetBundle LoadAssetBundle(string bundleName, int version)
	{
		return null;
	}

	public static AssetBundleCreateRequest LoadAssetBundleAsync(string bundleName, int version)
	{
		return null;
	}

	public static int GetVersionForCachedBundle(string bundleName)
	{
		return 0;
	}

	public static bool IsAssetBundleCached(string bundleName, int version)
	{
		return false;
	}

	public static bool RemoveFromCache(string bundleName, int version)
	{
		return false;
	}

	public static void ClearCache()
	{
	}

	private static void LoadCachedBundlesVersionInfo()
	{
	}

	private static void SaveCachedBundlesVersionInfo()
	{
	}

	private static void Log(string msg)
	{
	}

	private static void LogWarning(string msg)
	{
	}

	private static void LogError(string msg)
	{
	}
}
