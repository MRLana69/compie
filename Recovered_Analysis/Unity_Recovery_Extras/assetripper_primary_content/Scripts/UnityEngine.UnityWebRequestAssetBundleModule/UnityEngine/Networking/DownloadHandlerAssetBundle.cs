using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public sealed class DownloadHandlerAssetBundle : DownloadHandler
{
	public AssetBundle assetBundle => null;

	private static IntPtr Create(DownloadHandlerAssetBundle obj, string url, uint crc)
	{
		return (IntPtr)0;
	}

	private static IntPtr CreateCached(DownloadHandlerAssetBundle obj, string url, string name, Hash128 hash, uint crc)
	{
		return (IntPtr)0;
	}

	private void InternalCreateAssetBundle(string url, uint crc)
	{
	}

	private void InternalCreateAssetBundleCached(string url, string name, Hash128 hash, uint crc)
	{
	}

	public DownloadHandlerAssetBundle(string url, uint crc)
	{
	}

	public DownloadHandlerAssetBundle(string url, CachedAssetBundle cachedBundle, uint crc)
	{
	}

	protected override byte[] GetData()
	{
		return null;
	}

	protected override string GetText()
	{
		return null;
	}

	private static IntPtr CreateCached_Injected(DownloadHandlerAssetBundle obj, string url, string name, ref Hash128 hash, uint crc)
	{
		return (IntPtr)0;
	}
}
