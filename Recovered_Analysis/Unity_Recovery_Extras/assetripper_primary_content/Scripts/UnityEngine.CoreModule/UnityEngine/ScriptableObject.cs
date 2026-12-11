using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[ExtensionOfNativeClass]
[UnityEngine.Scripting.RequiredByNativeCode]
public class ScriptableObject : Object
{
	public static ScriptableObject CreateInstance(Type type)
	{
		return null;
	}

	public static T CreateInstance<T>() where T : ScriptableObject
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static void CreateScriptableObject([UnityEngine.Writable] ScriptableObject self)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset)
	{
		return null;
	}
}
