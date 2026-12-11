using System;
using Unity.Collections;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[ExcludeFromPreset]
public sealed class Cubemap : Texture
{
	public TextureFormat format => (TextureFormat)0;

	public override bool isReadable => false;

	internal bool isPreProcessed => false;

	public bool streamingMipmaps => false;

	public int streamingMipmapsPriority => 0;

	public int requestedMipmapLevel
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	internal bool loadAllMips
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public int desiredMipmapLevel
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public int loadingMipmapLevel
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public int loadedMipmapLevel
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool Internal_CreateImpl([UnityEngine.Writable] Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
	{
		return false;
	}

	private static void Internal_Create([UnityEngine.Writable] Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void UpdateExternalTexture(IntPtr nativeTexture)
	{
	}

	private void SetPixelImpl(int image, int x, int y, Color color)
	{
	}

	private Color GetPixelImpl(int image, int x, int y)
	{
		return default;
	}

	public void SmoothEdges(int smoothRegionWidthInPixels)
	{
	}

	public void SmoothEdges()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public Color[] GetPixels(CubemapFace face, int miplevel)
	{
		return null;
	}

	public Color[] GetPixels(CubemapFace face)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetPixels(Color[] colors, CubemapFace face, int miplevel)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool SetPixelDataImplArray(Array data, int mipLevel, int face, int elementSize, int dataArraySize, int sourceDataStartIndex = 0)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool SetPixelDataImpl(IntPtr data, int mipLevel, int face, int elementSize, int dataArraySize, int sourceDataStartIndex = 0)
	{
		return false;
	}

	public void SetPixels(Color[] colors, CubemapFace face)
	{
	}

	private IntPtr GetWritableImageData(int frame)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void ClearRequestedMipmapLevel()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool IsRequestedMipmapLevelLoaded()
	{
		return false;
	}

	public Cubemap(int width, DefaultFormat format, TextureCreationFlags flags)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public Cubemap(int width, GraphicsFormat format, TextureCreationFlags flags)
	{
	}

	public Cubemap(int width, TextureFormat format, int mipCount)
	{
	}

	public Cubemap(int width, GraphicsFormat format, TextureCreationFlags flags, int mipCount)
	{
	}

	internal Cubemap(int width, TextureFormat textureFormat, int mipCount, IntPtr nativeTex)
	{
	}

	internal Cubemap(int width, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex)
	{
	}

	public Cubemap(int width, TextureFormat textureFormat, bool mipChain)
	{
	}

	public static Cubemap CreateExternalTexture(int width, TextureFormat format, bool mipmap, IntPtr nativeTex)
	{
		return null;
	}

	public void SetPixelData<T>(T[] data, int mipLevel, CubemapFace face, int sourceDataStartIndex = 0)
	{
	}

	public void SetPixelData<T>(NativeArray<T> data, int mipLevel, CubemapFace face, int sourceDataStartIndex = 0) where T : struct
	{
	}

	public NativeArray<T> GetPixelData<T>(int mipLevel, CubemapFace face) where T : struct
	{
		return default;
	}

	public void SetPixel(CubemapFace face, int x, int y, Color color)
	{
	}

	public Color GetPixel(CubemapFace face, int x, int y)
	{
		return default;
	}

	public void Apply(bool updateMipmaps, bool makeNoLongerReadable)
	{
	}

	public void Apply(bool updateMipmaps)
	{
	}

	public void Apply()
	{
	}

	private static void ValidateIsNotCrunched(TextureCreationFlags flags)
	{
	}

	private void SetPixelImpl_Injected(int image, int x, int y, ref Color color)
	{
	}

	private void GetPixelImpl_Injected(int image, int x, int y, out Color ret)
	{
		ret = default;
	}
}
