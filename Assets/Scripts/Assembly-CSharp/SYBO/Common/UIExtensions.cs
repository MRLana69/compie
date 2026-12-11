using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	public static class UIExtensions
	{
		private static Vector3[] ObjectCornersHelper;

		public static void CopyLayout(this LayoutElement layoutElement, LayoutElement otherLayoutElement)
		{
		}

		public static Rect GetWorldRect(this RectTransform rectTransform)
		{
			return default;
		}

		public static void GetWorldRectNoAlloc(this RectTransform rectTransform, Vector3[] fourCornersArray, ref Rect worldRect)
		{
		}

		public static void GetLocalRectRelativeTo(this RectTransform source, Transform target, Vector3[] fourCornersArray, ref Rect worldRect)
		{
		}

		public static bool IsInsideViewport(this RectTransform target, Camera camera, RectTransform viewport = null)
		{
			return false;
		}
	}
}
