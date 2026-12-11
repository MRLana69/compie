using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class AnimationCurve : IEquatable<AnimationCurve>
{
	internal IntPtr m_Ptr;

	// C# has no syntax for parameterized property 'Item'.
	public Keyframe get_Item(int index)
	{
		return default;
	}

	public int length
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Destroy(IntPtr ptr)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static IntPtr Internal_Create(Keyframe[] keys)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool Internal_Equals(IntPtr other)
	{
		return false;
	}

	~AnimationCurve()
	{
	}

	[UnityEngine.Bindings.ThreadSafe]
	public float Evaluate(float time)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.NativeThrows]
	private Keyframe GetKey(int index)
	{
		return default;
	}

	public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd)
	{
		return null;
	}

	public static AnimationCurve EaseInOut(float timeStart, float valueStart, float timeEnd, float valueEnd)
	{
		return null;
	}

	public AnimationCurve(params Keyframe[] keys)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public AnimationCurve()
	{
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public bool Equals(AnimationCurve other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void GetKey_Injected(int index, out Keyframe ret)
	{
		ret = default;
	}
}
