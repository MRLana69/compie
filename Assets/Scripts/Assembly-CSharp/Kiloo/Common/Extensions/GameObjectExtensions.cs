using UnityEngine;

namespace Kiloo.Common.Extensions
{
	public static class GameObjectExtensions
	{
		public static GameObject Duplicate(this GameObject gameObject)
		{
			return null;
		}

		public static void SetLayerRecursively(this GameObject gameObject, int layer)
		{
		}

		public static void SetLayerRecursively(this GameObject gameObject, int layer, int layerToSkip)
		{
		}

		public static T GetOrAdd<T>(this GameObject go) where T : Component
		{
			return null;
		}

		public static T GetComponentInParents<T>(this GameObject gameObject) where T : Component
		{
			return null;
		}

		public static void Blink(this GameObject go)
		{
		}
	}
}
