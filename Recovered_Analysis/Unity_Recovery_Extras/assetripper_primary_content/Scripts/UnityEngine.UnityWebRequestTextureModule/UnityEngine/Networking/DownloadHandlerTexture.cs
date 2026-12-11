using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
public sealed class DownloadHandlerTexture : DownloadHandler
{
	private Texture2D mTexture;

	private bool mHasTexture;

	private bool mNonReadable;

	public Texture2D texture => null;

	private static IntPtr Create(DownloadHandlerTexture obj, bool readable)
	{
		return (IntPtr)0;
	}

	private void InternalCreateTexture(bool readable)
	{
	}

	public DownloadHandlerTexture()
	{
	}

	public DownloadHandlerTexture(bool readable)
	{
	}

	protected override byte[] GetData()
	{
		return null;
	}

	private Texture2D InternalGetTexture()
	{
		return null;
	}

	[UnityEngine.Bindings.NativeThrows]
	private Texture2D InternalGetTextureNative()
	{
		return null;
	}

	public static Texture2D GetContent(UnityWebRequest www)
	{
		return null;
	}
}
