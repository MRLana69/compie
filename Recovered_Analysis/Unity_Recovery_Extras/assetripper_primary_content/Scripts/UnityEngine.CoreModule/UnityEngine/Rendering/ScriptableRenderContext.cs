using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering;

[UnityEngine.Bindings.NativeType]
public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext>
{
	private static readonly ShaderTagId kRenderTypeTag;

	private IntPtr m_Ptr = (IntPtr)0;

	private int GetNumberOfCameras_Internal()
	{
		return 0;
	}

	private Camera GetCamera_Internal(int index)
	{
		return null;
	}

	internal ScriptableRenderContext(IntPtr ptr)
	{
	}

	internal int GetNumberOfCameras()
	{
		return 0;
	}

	internal Camera GetCamera(int index)
	{
		return null;
	}

	public bool Equals(ScriptableRenderContext other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static int GetNumberOfCameras_Internal_Injected(ref ScriptableRenderContext _unity_self)
	{
		return 0;
	}

	private static Camera GetCamera_Internal_Injected(ref ScriptableRenderContext _unity_self, int index)
	{
		return null;
	}
}
