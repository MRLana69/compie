using UnityEngine;

namespace Kiloo.Common.Utility
{
	public static class TransformUtility
	{
		public static Transform FindChild(Transform transform, string pattern)
		{
			return null;
		}

		public static Transform FindChild(Transform transform, string pattern, StringUtility.MatchType matchType)
		{
			return null;
		}

		public static Transform FindChild(Transform transform, string pattern, StringUtility.MatchType matchType, bool ignoreCase)
		{
			return null;
		}

		public static void AddAndResetChild(Transform transform, Transform child)
		{
		}

		public static int CountAllChildren(Transform parent)
		{
			return 0;
		}

		public static T GetComponentInParents<T>(Transform child) where T : Component
		{
			return null;
		}

		public static void SetLayerRecursively(Transform t, int layer)
		{
		}
	}
}
