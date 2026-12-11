using System;
using UnityEngine.Bindings;

namespace UnityEngine;

internal static class ResourcesAPIInternal
{
	[UnityEngine.Bindings.FreeFunction]
	public static Object[] FindObjectsOfTypeAll(Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static Shader FindShaderByName(string name)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeThrows]
	[UnityEngine.Bindings.FreeFunction]
	public static Object Load(string path, Type systemTypeInstance)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeThrows]
	[UnityEngine.Bindings.FreeFunction]
	public static Object[] LoadAll(string path, Type systemTypeInstance)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static ResourceRequest LoadAsyncInternal(string path, Type type)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void UnloadAsset(Object assetToUnload)
	{
	}
}
