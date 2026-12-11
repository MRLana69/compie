using System;
using UnityEngine.Bindings;

namespace UnityEngine;

[ExcludeFromPreset]
public class AssetBundle : Object
{
	private AssetBundle()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static AssetBundleCreateRequest LoadFromFileAsync_Internal(string path, uint crc, ulong offset)
	{
		return null;
	}

	public static AssetBundleCreateRequest LoadFromFileAsync(string path)
	{
		return null;
	}

	public static AssetBundleCreateRequest LoadFromFileAsync(string path, uint crc)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset)
	{
		return null;
	}

	public static AssetBundle LoadFromFile(string path, uint crc)
	{
		return null;
	}

	public Object LoadAsset(string name, Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	[UnityEngine.Bindings.NativeThrows]
	private Object LoadAsset_Internal(string name, Type type)
	{
		return null;
	}

	public AssetBundleRequest LoadAssetAsync(string name, Type type)
	{
		return null;
	}

	public Object[] LoadAssetWithSubAssets(string name, Type type)
	{
		return null;
	}

	public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name, Type type)
	{
		return null;
	}

	public Object[] LoadAllAssets()
	{
		return null;
	}

	public Object[] LoadAllAssets(Type type)
	{
		return null;
	}

	public AssetBundleRequest LoadAllAssetsAsync()
	{
		return null;
	}

	public AssetBundleRequest LoadAllAssetsAsync<T>()
	{
		return null;
	}

	public AssetBundleRequest LoadAllAssetsAsync(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	[UnityEngine.Bindings.NativeThrows]
	private AssetBundleRequest LoadAssetAsync_Internal(string name, Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public void Unload(bool unloadAllLoadedObjects)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	[UnityEngine.Bindings.NativeMethod]
	internal Object[] LoadAssetWithSubAssets_Internal(string name, Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeThrows]
	[UnityEngine.Bindings.NativeMethod]
	private AssetBundleRequest LoadAssetWithSubAssetsAsync_Internal(string name, Type type)
	{
		return null;
	}
}
