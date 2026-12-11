using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class Texture2D : Texture
{
	public TextureFormat format => (TextureFormat)0;

	public static Texture2D whiteTexture => null;

	public static Texture2D blackTexture => null;

	public static Texture2D redTexture => null;

	public static Texture2D grayTexture => null;

	public static Texture2D linearGrayTexture => null;

	public static Texture2D normalTexture => null;

	public override bool isReadable => false;

	public bool vtOnly => false;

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

	public int minimumMipmapLevel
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

	public int calculatedMipmapLevel
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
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

	public void Compress(bool highQuality)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool Internal_CreateImpl([UnityEngine.Writable] Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
	{
		return false;
	}

	private static void Internal_Create([UnityEngine.Writable] Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
	{
	}

	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable)
	{
	}

	private bool ResizeImpl(int width, int height)
	{
		return false;
	}

	private void SetPixelImpl(int image, int x, int y, Color color)
	{
	}

	private Color GetPixelImpl(int image, int x, int y)
	{
		return default;
	}

	private Color GetPixelBilinearImpl(int image, float u, float v)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool ResizeWithFormatImpl(int width, int height, GraphicsFormat format, bool hasMipMap)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool LoadRawTextureDataImpl(IntPtr data, int size)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool LoadRawTextureDataImplArray(byte[] data)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool SetPixelDataImplArray(Array data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = 0)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool SetPixelDataImpl(IntPtr data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = 0)
	{
		return false;
	}

	private IntPtr GetWritableImageData(int frame)
	{
		return (IntPtr)0;
	}

	private long GetRawImageDataSize()
	{
		return 0L;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void GenerateAtlasImpl(Vector2[] sizes, int padding, int atlasSize, [Out] Rect[] rect)
	{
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

	[UnityEngine.Bindings.FreeFunction]
	public void ClearMinimumMipmapLevel()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void UpdateExternalTexture(IntPtr nativeTex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetAllPixels32(Color32[] colors, int miplevel)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetBlockOfPixels32(int x, int y, int blockWidth, int blockHeight, Color32[] colors, int miplevel)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public byte[] GetRawTextureData()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight, int miplevel)
	{
		return null;
	}

	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Color32[] GetPixels32(int miplevel)
	{
		return null;
	}

	public Color32[] GetPixels32()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Rect[] PackTextures(Texture2D[] textures, int padding, int maximumAtlasSize, bool makeNoLongerReadable)
	{
		return null;
	}

	public Rect[] PackTextures(Texture2D[] textures, int padding, int maximumAtlasSize)
	{
		return null;
	}

	public Rect[] PackTextures(Texture2D[] textures, int padding)
	{
		return null;
	}

	internal Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags, int mipCount, IntPtr nativeTex)
	{
	}

	public Texture2D(int width, int height, DefaultFormat format, TextureCreationFlags flags)
	{
	}

	public Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags)
	{
	}

	public Texture2D(int width, int height, GraphicsFormat format, int mipCount, TextureCreationFlags flags)
	{
	}

	internal Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, IntPtr nativeTex)
	{
	}

	public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear)
	{
	}

	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear)
	{
	}

	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain)
	{
	}

	public Texture2D(int width, int height)
	{
	}

	public static Texture2D CreateExternalTexture(int width, int height, TextureFormat format, bool mipChain, bool linear, IntPtr nativeTex)
	{
		return null;
	}

	public void SetPixel(int x, int y, Color color)
	{
	}

	public void SetPixel(int x, int y, Color color, int mipLevel)
	{
	}

	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel)
	{
	}

	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors)
	{
	}

	public void SetPixels(Color[] colors, int miplevel)
	{
	}

	public void SetPixels(Color[] colors)
	{
	}

	public Color GetPixel(int x, int y)
	{
		return default;
	}

	public Color GetPixel(int x, int y, int mipLevel)
	{
		return default;
	}

	public Color GetPixelBilinear(float u, float v)
	{
		return default;
	}

	public Color GetPixelBilinear(float u, float v, int mipLevel)
	{
		return default;
	}

	public void LoadRawTextureData(IntPtr data, int size)
	{
	}

	public void LoadRawTextureData(byte[] data)
	{
	}

	public void LoadRawTextureData<T>(NativeArray<T> data) where T : struct
	{
	}

	public void SetPixelData<T>(T[] data, int mipLevel, int sourceDataStartIndex = 0)
	{
	}

	public void SetPixelData<T>(NativeArray<T> data, int mipLevel, int sourceDataStartIndex = 0) where T : struct
	{
	}

	public NativeArray<T> GetPixelData<T>(int mipLevel) where T : struct
	{
		return default;
	}

	public NativeArray<T> GetRawTextureData<T>() where T : struct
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

	public bool Resize(int width, int height)
	{
		return false;
	}

	public bool Resize(int width, int height, TextureFormat format, bool hasMipMap)
	{
		return false;
	}

	public bool Resize(int width, int height, GraphicsFormat format, bool hasMipMap)
	{
		return false;
	}

	public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps)
	{
	}

	[ExcludeFromDocs]
	public void ReadPixels(Rect source, int destX, int destY)
	{
	}

	public static bool GenerateAtlas(Vector2[] sizes, int padding, int atlasSize, List<Rect> results)
	{
		return false;
	}

	public void SetPixels32(Color32[] colors, int miplevel)
	{
	}

	public void SetPixels32(Color32[] colors)
	{
	}

	public void SetPixels32(int x, int y, int blockWidth, int blockHeight, Color32[] colors, int miplevel)
	{
	}

	public void SetPixels32(int x, int y, int blockWidth, int blockHeight, Color32[] colors)
	{
	}

	public Color[] GetPixels(int miplevel)
	{
		return null;
	}

	public Color[] GetPixels()
	{
		return null;
	}

	private void SetPixelImpl_Injected(int image, int x, int y, ref Color color)
	{
	}

	private void GetPixelImpl_Injected(int image, int x, int y, out Color ret)
	{
		ret = default;
	}

	private void GetPixelBilinearImpl_Injected(int image, float u, float v, out Color ret)
	{
		ret = default;
	}

	private void ReadPixelsImpl_Injected(ref Rect source, int destX, int destY, bool recalculateMipMaps)
	{
	}
}
