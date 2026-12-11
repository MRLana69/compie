using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class Caching
{
	public static bool compressionEnabled
	{
		set
		{
		}
	}

	public static bool ready => false;

	public static Cache defaultCache => default;

	public static Cache currentCacheForWriting
	{
		get
		{
			return default;
		}
		[UnityEngine.Bindings.NativeThrows]
		set
		{
		}
	}

	public static bool ClearCache()
	{
		return false;
	}

	public static bool ClearCache(int expiration)
	{
		return false;
	}

	internal static bool ClearCache_Int(int expiration)
	{
		return false;
	}

	public static bool ClearCachedVersion(string assetBundleName, Hash128 hash)
	{
		return false;
	}

	internal static bool ClearCachedVersionInternal(string assetBundleName, Hash128 hash)
	{
		return false;
	}

	public static bool ClearOtherCachedVersions(string assetBundleName, Hash128 hash)
	{
		return false;
	}

	public static bool ClearAllCachedVersions(string assetBundleName)
	{
		return false;
	}

	internal static bool ClearCachedVersions(string assetBundleName, Hash128 hash, bool keepInputVersion)
	{
		return false;
	}

	public static bool IsVersionCached(CachedAssetBundle cachedBundle)
	{
		return false;
	}

	internal static bool IsVersionCached(string url, string assetBundleName, Hash128 hash)
	{
		return false;
	}

	public static Cache AddCache(string cachePath)
	{
		return default;
	}

	internal static Cache AddCache(string cachePath, bool isReadonly)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static Cache GetCacheByPath(string cachePath)
	{
		return default;
	}

	private static bool ClearCachedVersionInternal_Injected(string assetBundleName, ref Hash128 hash)
	{
		return false;
	}

	private static bool ClearCachedVersions_Injected(string assetBundleName, ref Hash128 hash, bool keepInputVersion)
	{
		return false;
	}

	private static bool IsVersionCached_Injected(string url, string assetBundleName, ref Hash128 hash)
	{
		return false;
	}

	private static void AddCache_Injected(string cachePath, bool isReadonly, out Cache ret)
	{
		ret = default;
	}

	private static void GetCacheByPath_Injected(string cachePath, out Cache ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_defaultCache_Injected(out Cache ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_currentCacheForWriting_Injected(out Cache ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void set_currentCacheForWriting_Injected(ref Cache value)
	{
	}
}
