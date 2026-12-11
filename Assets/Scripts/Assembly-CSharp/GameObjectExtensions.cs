using UnityEngine;

public static class GameObjectExtensions
{
	public static T GetOrAddComponent<T>(this GameObject go) where T : Component
	{
		return null;
	}

	public static T CacheComponent<T>(this GameObject behaviour, ref T cacheVariable)
	{
		return default;
	}
}
