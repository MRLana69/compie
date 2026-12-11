using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

namespace UnityEngine;

[ExcludeFromPreset]
[UnityEngine.Scripting.UsedByNativeCode]
public sealed class GameObject : Object
{
	public Transform transform
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public int layer
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool active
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

	public bool activeSelf
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool activeInHierarchy
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool isStatic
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

	internal bool isStaticBatchable
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public string tag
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

	public Scene scene
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return default;
		}
	}

	public ulong sceneCullingMask
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0uL;
		}
	}

	public GameObject gameObject => null;

	[UnityEngine.Bindings.FreeFunction]
	public static GameObject CreatePrimitive(PrimitiveType type)
	{
		return null;
	}

	public T GetComponent<T>()
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Component GetComponent(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeWritableSelf]
	[UnityEngine.Bindings.FreeFunction]
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Component GetComponentByName(string type)
	{
		return null;
	}

	public Component GetComponent(string type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Component GetComponentInChildren(Type type, bool includeInactive)
	{
		return null;
	}

	public Component GetComponentInChildren(Type type)
	{
		return null;
	}

	[ExcludeFromDocs]
	public T GetComponentInChildren<T>()
	{
		return default;
	}

	public T GetComponentInChildren<T>(bool includeInactive)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Component GetComponentInParent(Type type, bool includeInactive)
	{
		return null;
	}

	public Component GetComponentInParent(Type type)
	{
		return null;
	}

	[ExcludeFromDocs]
	public T GetComponentInParent<T>()
	{
		return default;
	}

	public T GetComponentInParent<T>(bool includeInactive)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList)
	{
		return null;
	}

	public Component[] GetComponents(Type type)
	{
		return null;
	}

	public T[] GetComponents<T>()
	{
		return null;
	}

	public void GetComponents(Type type, List<Component> results)
	{
	}

	public void GetComponents<T>(List<T> results)
	{
	}

	[ExcludeFromDocs]
	public Component[] GetComponentsInChildren(Type type)
	{
		return null;
	}

	public Component[] GetComponentsInChildren(Type type, bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInChildren<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInChildren<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInChildren<T>()
	{
		return null;
	}

	public void GetComponentsInChildren<T>(List<T> results)
	{
	}

	[ExcludeFromDocs]
	public Component[] GetComponentsInParent(Type type)
	{
		return null;
	}

	public Component[] GetComponentsInParent(Type type, bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInParent<T>(bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInParent<T>()
	{
		return null;
	}

	public bool TryGetComponent<T>(out T component)
	{
		component = default;
		return false;
	}

	public bool TryGetComponent(Type type, out Component component)
	{
		component = null;
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Component TryGetComponentInternal(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.NativeWritableSelf]
	internal void TryGetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
	{
	}

	public static GameObject FindWithTag(string tag)
	{
		return null;
	}

	public void SendMessageUpwards(string methodName, SendMessageOptions options)
	{
	}

	public void SendMessage(string methodName, SendMessageOptions options)
	{
	}

	public void BroadcastMessage(string methodName, SendMessageOptions options)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Component AddComponentInternal(string className)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Component Internal_AddComponentWithType(Type componentType)
	{
		return null;
	}

	public Component AddComponent(Type componentType)
	{
		return null;
	}

	public T AddComponent<T>() where T : Component
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public void SetActive(bool value)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	[Obsolete]
	public void SetActiveRecursively(bool state)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool CompareTag(string tag)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static GameObject FindGameObjectWithTag(string tag)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static GameObject[] FindGameObjectsWithTag(string tag)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SendMessageUpwards(string methodName, object value, SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void SendMessageUpwards(string methodName, object value)
	{
	}

	[ExcludeFromDocs]
	public void SendMessageUpwards(string methodName)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SendMessage(string methodName, object value, SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void SendMessage(string methodName, object value)
	{
	}

	[ExcludeFromDocs]
	public void SendMessage(string methodName)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void BroadcastMessage(string methodName, object parameter)
	{
	}

	[ExcludeFromDocs]
	public void BroadcastMessage(string methodName)
	{
	}

	public GameObject(string name)
	{
	}

	public GameObject()
	{
	}

	public GameObject(string name, params Type[] components)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_CreateGameObject([UnityEngine.Writable] GameObject self, string name)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static GameObject Find(string name)
	{
		return null;
	}

	[SpecialName]
	private void get_scene_Injected(out Scene ret)
	{
		ret = default;
	}
}
