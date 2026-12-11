using UnityEngine.Bindings;

namespace UnityEngine;

public static class ImageConversion
{
	[UnityEngine.Bindings.NativeMethod]
	public static byte[] EncodeToPNG(this Texture2D tex)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public static byte[] EncodeToJPG(this Texture2D tex, int quality)
	{
		return null;
	}

	public static byte[] EncodeToJPG(this Texture2D tex)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public static bool LoadImage(this Texture2D tex, byte[] data, bool markNonReadable)
	{
		return false;
	}

	public static bool LoadImage(this Texture2D tex, byte[] data)
	{
		return false;
	}
}
