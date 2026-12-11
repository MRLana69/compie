using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public sealed class Coroutine : YieldInstruction
{
	internal IntPtr m_Ptr;

	private Coroutine()
	{
	}

	~Coroutine()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void ReleaseCoroutine(IntPtr ptr)
	{
	}
}
