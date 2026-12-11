using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common.Utilities
{
	public static class GameObjectUtil
	{
		private struct HierarchyDepthContainer
		{
			public Component Component;

			public int HierarchyCount;

			public int Index;

			public HierarchyDepthContainer(Component component, int index)
			{
				Component = null;
				HierarchyCount = 0;
				Index = 0;
			}
		}

		public static string GetLongName(this Component comp)
		{
			return null;
		}

		public static string GetLongName(this GameObject obj)
		{
			return null;
		}

		public static GameObject Instantiate(GameObject go)
		{
			return null;
		}

		public static GameObject Instantiate(Transform transform)
		{
			return null;
		}

		public static Transform InstantiateTransform(GameObject go)
		{
			return null;
		}

		public static Transform InstantiateTransform(Transform transform)
		{
			return null;
		}

		public static T AddComponentIfMissing<T>(this Component comp) where T : Component
		{
			return null;
		}

		public static T AddComponentIfMissing<T>(this GameObject go) where T : Component
		{
			return null;
		}

		public static Component AddComponentIfMissing(this Component comp, Type type)
		{
			return null;
		}

		public static Component AddComponentIfMissing(this GameObject go, Type type)
		{
			return null;
		}

		public static void ResetLocal(this Transform transform)
		{
		}

		public static void ResetLocalPosition(this Transform transform)
		{
		}

		public static void ResetLocalRotation(this Transform transform)
		{
		}

		public static void ResetLocalScale(this Transform transform)
		{
		}

		public static void UnparentAndDestroy(this Transform transform)
		{
		}

		public static void UnparentAndDestroy(this GameObject go)
		{
		}

		public static bool IsDestroyed(this GameObject gameObject)
		{
			return false;
		}

		public static int ComparePositionZ(Vector3 lhs, Vector3 rhs)
		{
			return 0;
		}

		public static void SortTransformChildren(this Transform parentTransform, Comparison<Transform> cmp)
		{
		}

		public static bool IsPrefab(this GameObject go)
		{
			return false;
		}

		public static void GetComponentsInChildrenBFS<T>(this Component c, bool includeInactive, List<T> result) where T : Component
		{
		}

		public static void GetComponentsInChildrenBFS<T>(this Component c, bool includeInactive, List<T> result, bool includeSelf) where T : Component
		{
		}

		public static void GetComponentsInChildrenBFS<T>(this Component c, bool includeInactive, List<T> result, bool includeSelf, int searchDepth) where T : Component
		{
		}

		public static T[] GetComponentsInChildrenBFS<T>(this GameObject go) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this GameObject go, bool includeInactive) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this Component c) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this Component c, bool includeInactive) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this Component c, bool includeInactive, bool includeSelf) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this Component c, bool includeInactive, bool includeSelf, int searchDepth) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this GameObject go, bool includeInactive, bool includeSelf) where T : Component
		{
			return null;
		}

		public static T[] GetComponentsInChildrenBFS<T>(this GameObject go, bool includeInactive, bool includeSelf, int searchDepth) where T : Component
		{
			return null;
		}

		public static void GetComponentsInChildrenBFS<T>(this GameObject go, bool includeInactive, List<T> result) where T : Component
		{
		}

		public static void GetComponentsInChildrenBFS<T>(this GameObject go, bool includeInactive, List<T> result, bool includeSelf) where T : Component
		{
		}

		public static void GetComponentsInChildrenBFS<T>(this GameObject go, bool includeInactive, List<T> result, bool includeSelf, int searchDepth) where T : Component
		{
		}

		public static Component[] GetComponentsInChildrenBFS(this Component c, Type type)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this Component c, Type type, bool includeInactive)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this Component c, Type type, bool includeInactive, bool includeSelf)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this Component c, Type type, bool includeInactive, bool includeSelf, int searchDepth)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this GameObject go, Type type)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this GameObject go, Type type, bool includeInactive)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this GameObject go, Type type, bool includeInactive, bool includeSelf)
		{
			return null;
		}

		public static Component[] GetComponentsInChildrenBFS(this GameObject go, Type type, bool includeInactive, bool includeSelf, int searchDepth)
		{
			return null;
		}

		public static void GetComponentsInChildrenBFS(this GameObject go, Type type, bool includeInactive, List<Component> result, bool includeSelf, int searchDepth)
		{
		}
	}
}
