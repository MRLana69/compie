using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Subway.Info;
using UI.Screens.CharacterScreenInternal;
using UnityEngine;

public class AssetBundleManager
{
	public const string COMPRESSION_SIGNATURE = "subway_bundles";

	private const string ASSET_BUNDLE_RESOURCES_PATH = "AssetBundles";

	private const string ASSET_BUNDLES_ROOT_PATH = "..\\..\\AssetBundles";

	private const string EDITOR_ASSET_BUNDLE_CACHE_PATH = "..\\EditorCache";

	private const string UNCOMPRESSED_ASSET_BUNDLE_ANDROID_FOLDER = "android";

	private const string UNCOMPRESSED_ASSET_BUNDLE_IOS_FOLDER = "ios";

	private const string UNCOMPRESSED_ASSET_BUNDLE_STANDALONE_FOLDER = "standalone";

	private const string TEMPORARY_EDITOR_ASSET_BUNDLE_FOLDER = "Temp";

	private const string DEBUG_TAG = "[AssetBundleManager]: ";

	private const char VALUE_SEPARATOR = '-';

	private const char ITEM_SEPARATOR = ',';

	private const string ASSET_BUNDLE_SERVER_URL_OS_KEY = "asset_bundle_server";

	private const string ASSET_BUNDLE_SERVER_IOS_FOLDER_OS_KEY = "asset_bundle_server_ios_folder";

	private const string ASSET_BUNDLE_SERVER_ANDROID_FOLDER_OS_KEY = "asset_bundle_server_android_folder";

	private const string ASSET_BUNDLE_REQUEST_TIMEOUT_OS_KEY = "asset_bundle_request_timeout";

	private const string ASSET_BUNDLE_REQUEST_MAX_BACKOFF_TIME_OS_KEY = "asset_bundle_request_max_backoff_time";

	private const string ASSET_BUNDLE_DOWNLOAD_REST_TIME_OS_KEY = "asset_bundle_download_rest_time";

	private const string ASSET_BUNDLE_IS_USING_EXTENSION_OS_KEY = "asset_bundle_using_extension";

	private const string ASSET_BUNDLE_EXTENSION_OS_KEY = "asset_bundle_extension";

	private const int SIMULTANEOUS_CHARACTER_BUNDLE_REQUESTS_LOW = 3;

	private const int SIMULTANEOUS_CHARACTER_BUNDLE_REQUESTS_HIGH = 6;

	private static string _assetBundleBaseServerUrl;

	private static string _serverDirIos;

	private static string _serverDirAndroid;

	private static float _requestDownloadTimeout;

	private static float _requestMaxBackoffTime;

	private static float _downloadAttemptRestTime;

	private static bool _usingBundleExtension;

	private static string _assetBundleExtension;

	private AssetBundleVersionControl _versionControl;

	private List<string> _assetBundlesLoading;

	private Dictionary<string, AssetBundle> _loadedAssetBundles;

	private Dictionary<string, bool> _pendingUnloads;

	private List<KeyValuePair<string, Action<AssetBundle>>> _pendingRequests;

	private List<CharacterModelRequest.CharacterBundleRequest> _pendingCharacterBundleRequests;

	private List<CharacterModelRequest.CharacterBundleRequest> _activeCharacterBundleRequests;

	private int _simultaneousCharacterBundleRequests;

	private Dictionary<string, int> _pendingDownloads;

	private bool _isDownloading;

	private float _lastInitializedDownloads;

	private bool _downloadableBundlesUpdated;

	private IEnumerator _currentDownloaderCoroutine;

	private static AssetBundleManager _instance;

	private bool _delayedAvailabilityCheck;

	private int attemptingToPrecacheAmount;

	private int succesfullyPrecached;

	private int attemptingToDownloadAmount;

	private int succesfullyDownloaded;

	public static AssetBundleManager Instance
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	private AssetBundleManager()
	{
	}

	private string GetAssetBundlesServerURL(string bundleName)
	{
		return null;
	}

	private string GetEditorBundlesPath(string bundleName)
	{
		return null;
	}

	public static string GetAssetBundlesCachePath()
	{
		return null;
	}

	private static string GetAbsolutePath(string path)
	{
		return null;
	}

	public void GetAssetBundle(string bundleName, Action<AssetBundle> requestResultHandler, bool asynchronous = false)
	{
	}

	private void RequestAssetBundle(string bundleName, Action<AssetBundle> requestResultHandler, bool asynchronous = false)
	{
	}

	private IEnumerator LoadAssetBundleAsync(string bundleName, int cachedVersion, Action<AssetBundle> requestResultHandler)
	{
		return null;
	}

	private void OnRequestFinished(string bundleName, AssetBundle assetBundle, Action<AssetBundle> requestResultHandler)
	{
	}

	private IEnumerator ProcessCharacterBundleRequests()
	{
		return null;
	}

	public void EnqueueAsyncCharacterBundleRequest(Characters.CharacterId characterId, int theme, Action onBundlesLoaded, CharacterModelRequest modelRequest)
	{
	}

	public void RemoveAsyncCharacterBundleRequest(CharacterModelRequest modelRequest)
	{
	}

	public void CharacterBundleRequestCompleted(CharacterModelRequest.CharacterBundleRequest request)
	{
	}

	public void CancelCharacterBundleRequest(CharacterModelRequest.CharacterBundleRequest request)
	{
	}

	public IEnumerator<float> CacheNeededAssetBundles()
	{
		return null;
	}

	private void OnEventChanged()
	{
	}

	private void DelayedAvailabilityCheck()
	{
	}

	public void PerformAvailabilityCheck()
	{
	}

	private bool CacheAssetBundle(string bundleName, int version, byte[] bundleBytes = null)
	{
		return false;
	}

	public void UnloadAssetBundle(string bundleName, bool unloadAllLoadedObjects)
	{
	}

	public static void ClearCache()
	{
	}

	private IEnumerator UnloadBundlesCoroutine()
	{
		return null;
	}

	private void InitializeDownloadRequests()
	{
	}

	private void OnDownloadableAssetBundlesUpdated()
	{
	}

	private void AddAssetBundleDownloadRequest(string bundleName, int version)
	{
	}

	public void ResumeAssetBundlesDownload()
	{
	}

	private bool AllowedToInitializeDownloads()
	{
		return false;
	}

	private void StopAssetbundlesDownload()
	{
	}

	private IEnumerator DownloadAllAssetBundles()
	{
		return null;
	}

	private IEnumerator DownloadAssetBundle(string bundleName, int version)
	{
		return null;
	}

	private void DownloadFailedFor(string bundleName, int version)
	{
	}

	private void ResolveDownloadRequest(string bundleName, int version)
	{
	}

	public static string SerializeAssetBundleVersionData(Dictionary<string, int> versionData)
	{
		return null;
	}

	public static Dictionary<string, int> ParseAssetBundleVersionData(string serializedData)
	{
		return null;
	}

	public string GetPreCachedBundles()
	{
		return null;
	}

	public string GetDownloadedBundles()
	{
		return null;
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

	private void DebugRequestStatus(string bundleName)
	{
	}
}
