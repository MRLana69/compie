using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class Object
{
	private IntPtr m_CachedPtr;

	internal static int OffsetOfInstanceIDInCPlusPlusObject;

	private const string objectIsNullMessage = "The Object you want to instantiate is null.";

	private const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake.";

	public string name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HideFlags hideFlags
	{
		get
		{
			return HideFlags.None;
		}
		set
		{
		}
	}

	public int GetInstanceID()
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static implicit operator bool(Object exists)
	{
		return false;
	}

	private static bool CompareBaseObjects(Object lhs, Object rhs)
	{
		return false;
	}

	private void EnsureRunningOnMainThread()
	{
	}

	private static bool IsNativeObjectAlive(Object o)
	{
		return false;
	}

	private IntPtr GetCachedPtr()
	{
		return (IntPtr)0;
	}

	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation)
	{
		return null;
	}

	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent)
	{
		return null;
	}

	public static Object Instantiate(Object original)
	{
		return null;
	}

	public static Object Instantiate(Object original, Transform parent)
	{
		return null;
	}

	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace)
	{
		return null;
	}

	public static T Instantiate<T>(T original) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Transform parent) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public static void Destroy(Object obj, float t)
	{
	}

	[ExcludeFromDocs]
	public static void Destroy(Object obj)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public static void DestroyImmediate(Object obj, bool allowDestroyingAssets)
	{
	}

	[ExcludeFromDocs]
	public static void DestroyImmediate(Object obj)
	{
	}

	public static Object[] FindObjectsOfType(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static Object[] FindObjectsOfType(Type type, bool includeInactive)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void DontDestroyOnLoad(Object target)
	{
	}

	[Obsolete]
	public static void DestroyObject(Object obj, float t)
	{
	}

	[Obsolete]
	[ExcludeFromDocs]
	public static void DestroyObject(Object obj)
	{
	}

	[Obsolete]
	public static Object[] FindSceneObjectsOfType(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	[Obsolete]
	public static Object[] FindObjectsOfTypeIncludingAssets(Type type)
	{
		return null;
	}

	public static T[] FindObjectsOfType<T>() where T : Object
	{
		return null;
	}

	public static T[] FindObjectsOfType<T>(bool includeInactive) where T : Object
	{
		return null;
	}

	public static T FindObjectOfType<T>() where T : Object
	{
		return null;
	}

	public static T FindObjectOfType<T>(bool includeInactive) where T : Object
	{
		return null;
	}

	[Obsolete]
	public static Object[] FindObjectsOfTypeAll(Type type)
	{
		return null;
	}

	private static void CheckNullArgument(object arg, string message)
	{
	}

	public static Object FindObjectOfType(Type type)
	{
		return null;
	}

	public static Object FindObjectOfType(Type type, bool includeInactive)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool operator ==(Object x, Object y)
	{
		return false;
	}

	public static bool operator !=(Object x, Object y)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static int GetOffsetOfInstanceIDInCPlusPlusObject()
	{
		return 0;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static bool CurrentThreadIsMainThread()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Object Internal_CloneSingle(Object data)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Object Internal_InstantiateSingleWithParent(Object data, Transform parent, Vector3 pos, Quaternion rot)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string ToString(Object obj)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetName(Object obj)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static bool IsPersistent(Object obj)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetName(Object obj, string name)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	internal static bool DoesObjectWithInstanceIDExist(int instanceID)
	{
		return false;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	[UnityEngine.Bindings.FreeFunction]
	internal static Object FindObjectFromInstanceID(int instanceID)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.VisibleToOtherModules]
	internal static Object ForceLoadFromInstanceID(int instanceID)
	{
		return null;
	}

	private static Object Internal_InstantiateSingle_Injected(Object data, ref Vector3 pos, ref Quaternion rot)
	{
		return null;
	}

	private static Object Internal_InstantiateSingleWithParent_Injected(Object data, Transform parent, ref Vector3 pos, ref Quaternion rot)
	{
		return null;
	}
}
