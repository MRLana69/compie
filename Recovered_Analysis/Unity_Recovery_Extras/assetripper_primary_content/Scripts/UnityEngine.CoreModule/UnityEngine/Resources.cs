using System;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class Resources
{
	internal static T[] ConvertObjects<T>(Object[] rawObjects) where T : Object
	{
		return null;
	}

	public static Object[] FindObjectsOfTypeAll(Type type)
	{
		return null;
	}

	public static Object Load(string path)
	{
		return null;
	}

	public static T Load<T>(string path) where T : Object
	{
		return null;
	}

	public static Object Load(string path, Type systemTypeInstance)
	{
		return null;
	}

	public static ResourceRequest LoadAsync(string path, Type type)
	{
		return null;
	}

	public static Object[] LoadAll(string path, Type systemTypeInstance)
	{
		return null;
	}

	public static T[] LoadAll<T>(string path) where T : Object
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static Object GetBuiltinResource(Type type, string path)
	{
		return null;
	}

	public static T GetBuiltinResource<T>(string path) where T : Object
	{
		return null;
	}

	public static void UnloadAsset(Object assetToUnload)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static AsyncOperation UnloadUnusedAssets()
	{
		return null;
	}
}
