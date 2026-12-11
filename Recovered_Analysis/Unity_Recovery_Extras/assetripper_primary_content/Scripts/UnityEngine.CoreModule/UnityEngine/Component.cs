using System;
using System.Collections.Generic;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public class Component : Object
{
	public Transform transform
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public GameObject gameObject
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public Component GetComponent(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
	{
	}

	public T GetComponent<T>()
	{
		return default;
	}

	public bool TryGetComponent<T>(out T component)
	{
		component = default;
		return false;
	}

	public Component GetComponentInChildren(Type t, bool includeInactive)
	{
		return null;
	}

	public T GetComponentInChildren<T>(bool includeInactive)
	{
		return default;
	}

	[ExcludeFromDocs]
	public T GetComponentInChildren<T>()
	{
		return default;
	}

	public T[] GetComponentsInChildren<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInChildren<T>(bool includeInactive, List<T> result)
	{
	}

	public T[] GetComponentsInChildren<T>()
	{
		return null;
	}

	public void GetComponentsInChildren<T>(List<T> results)
	{
	}

	public Component GetComponentInParent(Type t)
	{
		return null;
	}

	public T GetComponentInParent<T>()
	{
		return default;
	}

	public T[] GetComponentsInParent<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInParent<T>()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetComponentsForListInternal(Type searchType, object resultList)
	{
	}

	public void GetComponents(Type type, List<Component> results)
	{
	}

	public void GetComponents<T>(List<T> results)
	{
	}

	public T[] GetComponents<T>()
	{
		return null;
	}

	public bool CompareTag(string tag)
	{
		return false;
	}
}
