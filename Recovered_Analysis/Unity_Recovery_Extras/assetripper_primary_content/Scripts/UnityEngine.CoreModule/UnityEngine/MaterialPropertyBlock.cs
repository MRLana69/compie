using System;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class MaterialPropertyBlock
{
	internal IntPtr m_Ptr;

	[UnityEngine.Bindings.ThreadSafe]
	private float GetFloatImpl(int name)
	{
		return 0f;
	}

	[UnityEngine.Bindings.ThreadSafe]
	private Vector4 GetVectorImpl(int name)
	{
		return default;
	}

	[UnityEngine.Bindings.ThreadSafe]
	private Color GetColorImpl(int name)
	{
		return default;
	}

	[UnityEngine.Bindings.ThreadSafe]
	private Texture GetTextureImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static IntPtr CreateImpl()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static void DestroyImpl(IntPtr mpb)
	{
	}

	~MaterialPropertyBlock()
	{
	}

	private void Dispose()
	{
	}

	public float GetFloat(int nameID)
	{
		return 0f;
	}

	public Vector4 GetVector(int nameID)
	{
		return default;
	}

	public Color GetColor(int nameID)
	{
		return default;
	}

	public Texture GetTexture(int nameID)
	{
		return null;
	}

	private void GetVectorImpl_Injected(int name, out Vector4 ret)
	{
		ret = default;
	}

	private void GetColorImpl_Injected(int name, out Color ret)
	{
		ret = default;
	}
}
