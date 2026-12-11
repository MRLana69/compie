using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.UsedByNativeCode]
public class RectOffset : IFormattable
{
	[NonSerialized]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal IntPtr m_Ptr;

	private readonly object m_SourceStyle;

	[UnityEngine.Bindings.NativeProperty]
	public int left
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int right
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int top
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int bottom
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int horizontal => 0;

	public int vertical => 0;

	public RectOffset()
	{
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal RectOffset(object sourceStyle, IntPtr source)
	{
	}

	~RectOffset()
	{
	}

	public RectOffset(int left, int right, int top, int bottom)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	private void Destroy()
	{
	}

	[UnityEngine.ThreadAndSerializationSafe]
	private static IntPtr InternalCreate()
	{
		return (IntPtr)0;
	}

	[UnityEngine.ThreadAndSerializationSafe]
	private static void InternalDestroy(IntPtr ptr)
	{
	}

	public Rect Remove(Rect rect)
	{
		return default;
	}

	private void Remove_Injected(ref Rect rect, out Rect ret)
	{
		ret = default;
	}
}
