using UnityEngine;

public abstract class ScriptableSingleton<T> : ScriptableObject where T : ScriptableSingleton<T>
{
	private static T _cachedInstance;

	private static string _fileName => null;

	private static string _resourcePath => null;

	public static T instance => null;

	protected virtual void OnCreate()
	{
	}
}
