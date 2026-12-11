using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class Gradient : IEquatable<Gradient>
{
	internal IntPtr m_Ptr;

	public GradientColorKey[] colorKeys
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public GradientAlphaKey[] alphaKeys
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	private static IntPtr Init()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void Cleanup()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool Internal_Equals(IntPtr other)
	{
		return false;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public Gradient()
	{
	}

	~Gradient()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public Color Evaluate(float time)
	{
		return default;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public bool Equals(Gradient other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void Evaluate_Injected(float time, out Color ret)
	{
		ret = default;
	}
}
