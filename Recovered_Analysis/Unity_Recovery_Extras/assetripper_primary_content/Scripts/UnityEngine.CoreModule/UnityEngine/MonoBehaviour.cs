using System;
using System.Collections;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[ExtensionOfNativeClass]
[UnityEngine.Scripting.RequiredByNativeCode]
public class MonoBehaviour : Behaviour
{
	public bool useGUILayout
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsInvoking()
	{
		return false;
	}

	public void CancelInvoke()
	{
	}

	public void Invoke(string methodName, float time)
	{
	}

	public void InvokeRepeating(string methodName, float time, float repeatRate)
	{
	}

	public void CancelInvoke(string methodName)
	{
	}

	public bool IsInvoking(string methodName)
	{
		return false;
	}

	[ExcludeFromDocs]
	public Coroutine StartCoroutine(string methodName)
	{
		return null;
	}

	public Coroutine StartCoroutine(string methodName, object value)
	{
		return null;
	}

	public Coroutine StartCoroutine(IEnumerator routine)
	{
		return null;
	}

	[Obsolete]
	public Coroutine StartCoroutine_Auto(IEnumerator routine)
	{
		return null;
	}

	public void StopCoroutine(IEnumerator routine)
	{
	}

	public void StopCoroutine(Coroutine routine)
	{
	}

	public void StopCoroutine(string methodName)
	{
	}

	public void StopAllCoroutines()
	{
	}

	public static void print(object message)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_CancelInvokeAll(MonoBehaviour self)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool Internal_IsInvokingAll(MonoBehaviour self)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void InvokeDelayed(MonoBehaviour self, string methodName, float time, float repeatRate)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void CancelInvoke(MonoBehaviour self, string methodName)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool IsInvoking(MonoBehaviour self, string methodName)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool IsObjectMonoBehaviour(Object obj)
	{
		return false;
	}

	private Coroutine StartCoroutineManaged(string methodName, object value)
	{
		return null;
	}

	private Coroutine StartCoroutineManaged2(IEnumerator enumerator)
	{
		return null;
	}

	private void StopCoroutineManaged(Coroutine routine)
	{
	}

	private void StopCoroutineFromEnumeratorManaged(IEnumerator routine)
	{
	}

	internal string GetScriptClassName()
	{
		return null;
	}
}
