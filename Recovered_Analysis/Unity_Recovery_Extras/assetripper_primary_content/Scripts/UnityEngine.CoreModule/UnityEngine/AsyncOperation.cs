using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class AsyncOperation : YieldInstruction
{
	internal IntPtr m_Ptr;

	private Action<AsyncOperation> m_completeCallback;

	public bool isDone
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public float progress
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0f;
		}
	}

	public int priority
	{
		[UnityEngine.Bindings.NativeMethod]
		set
		{
		}
	}

	public bool allowSceneActivation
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

	public event Action<AsyncOperation> completed
	{
		add
		{
		}
		remove
		{
		}
	}

	[UnityEngine.Bindings.NativeMethod]
	private static void InternalDestroy(IntPtr ptr)
	{
	}

	~AsyncOperation()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal void InvokeCompletionEvent()
	{
	}
}
