using System;
using UnityEngine.Bindings;

namespace UnityEngine;

public static class JsonUtility
{
	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.ThreadSafe]
	private static string ToJsonInternal(object obj, bool prettyPrint)
	{
		return null;
	}

	[UnityEngine.Bindings.ThreadSafe]
	[UnityEngine.Bindings.FreeFunction]
	private static object FromJsonInternal(string json, object objectToOverwrite, Type type)
	{
		return null;
	}

	public static string ToJson(object obj)
	{
		return null;
	}

	public static string ToJson(object obj, bool prettyPrint)
	{
		return null;
	}

	public static T FromJson<T>(string json)
	{
		return default;
	}

	public static object FromJson(string json, Type type)
	{
		return null;
	}

	public static void FromJsonOverwrite(string json, object objectToOverwrite)
	{
	}
}
