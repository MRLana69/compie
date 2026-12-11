using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[UnityEngine.Bindings.NativeType]
public sealed class AnimationClip : Motion
{
	[UnityEngine.Bindings.NativeProperty]
	public float length => 0f;

	[UnityEngine.Bindings.NativeProperty]
	internal float startTime => 0f;

	[UnityEngine.Bindings.NativeProperty]
	internal float stopTime => 0f;

	[UnityEngine.Bindings.NativeProperty]
	public float frameRate
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public WrapMode wrapMode
	{
		get
		{
			return WrapMode.Default;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public Bounds localBounds
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool legacy
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
		[UnityEngine.Bindings.NativeMethod]
		set
		{
		}
	}

	public bool humanMotion
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool empty
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool hasGenericRootTransform
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool hasMotionFloatCurves
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool hasMotionCurves
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool hasRootCurves
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	internal bool hasRootMotion
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
	}

	public AnimationEvent[] events
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_CreateAnimationClip([UnityEngine.Writable] AnimationClip self)
	{
	}

	public void SampleAnimation(GameObject go, float time)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static void SampleAnimation(GameObject go, AnimationClip clip, float inTime, WrapMode wrapMode)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetCurve(string relativePath, Type type, string propertyName, AnimationCurve curve)
	{
	}

	public void EnsureQuaternionContinuity()
	{
	}

	public void ClearCurves()
	{
	}

	public void AddEvent(AnimationEvent evt)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void AddEventInternal(object evt)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetEventsInternal(Array value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private Array GetEventsInternal()
	{
		return null;
	}

	[SpecialName]
	private void get_localBounds_Injected(out Bounds ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localBounds_Injected(ref Bounds value)
	{
	}
}
