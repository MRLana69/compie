using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common.Utilities
{
	public class HierarchyUtility : MonoBehaviour
	{
		public static GameObject GetGameObjectByHierarchyPathType(HierarchyPathType hierarchyPathType)
		{
			return null;
		}

		public static void ReparentByHierarchyPathType(Transform childTransform, HierarchyPathType hierarchyPathType, bool worldPositionStays = false)
		{
		}

		public static void ReparentByHierarchyPathType(Transform childTransform, HierarchyPathType hierarchyPathType, Vector3 newWorldPosition)
		{
		}

		public static void Reparent(Transform childTransform, Transform parentTransform, bool worldPositionStays = false)
		{
		}

		public static void Reparent(Transform childTransform, Transform parentTransform, Vector3 newLocalPosition)
		{
		}

		public static void SetAsLastSibling(Transform transform)
		{
		}

		public static void InstantiatePrefabList(List<GameObject> prefabGOs, Transform parentTransform, Vector3 paddingBetweenVector3)
		{
		}

		public static Bounds GetBounds(GameObject gameObject)
		{
			return default;
		}

		public static bool HasBounds(GameObject gameObject)
		{
			return false;
		}

		private static GameObject _GetGameObjectByHierarchyPathString(string hierarchyPathString)
		{
			return null;
		}

		private static T _GetComponentOrAddComponent<T>(GameObject go) where T : Component
		{
			return null;
		}

		private static bool _HasGameObjectByHierarchyPathString(string hierarchyPathString)
		{
			return false;
		}
	}
}
