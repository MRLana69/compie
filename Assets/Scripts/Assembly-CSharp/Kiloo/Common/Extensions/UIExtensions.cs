using UnityEngine;

namespace Kiloo.Common.Extensions
{
	public static class UIExtensions
	{
		public static void DrawBounds(this Bounds b, Color col)
		{
		}

		public static Vector4 GetEndPositions(this Transform transform, Renderer[] renderers = null)
		{
			return default;
		}

		public static void PositionOnWidget(this Transform t, UIWidget w, Camera modelCamera = null, Camera widgetCamera = null, UIWidget.Pivot pivot = UIWidget.Pivot.Center)
		{
		}

		public static void SimpleFitToWidget(this Transform transform, UIWidget widget, bool fitHorizontal = true)
		{
		}

		public static Bounds CalculateMeshBounds(this Transform t)
		{
			return default;
		}

		public static Bounds CalculateRendererBounds(this Transform t)
		{
			return default;
		}

		public static void CenterAlignOnZero(this UIGrid grid)
		{
		}

		public static void CenterAlignOnZero(this UITable table)
		{
		}

		public static float CenterChildrenHorizontally(this Transform t, float padding)
		{
			return 0f;
		}

		public static float CenterChildrenHorizontally(Transform[] children, float padding, Transform parent)
		{
			return 0f;
		}

		public static float CenterTransformsHorizontalFixedWidth(Transform[] transforms, float width, float padding)
		{
			return 0f;
		}

		public static float AlignChildrenHorizontally(this Transform t, float padding, bool leftAligned)
		{
			return 0f;
		}

		private static float AlignChildrenHorizontally(Transform[] children, float padding, Transform parent, bool leftAligned)
		{
			return 0f;
		}

		public static float CenterChildrenVertically(this Transform t, float padding)
		{
			return 0f;
		}

		private static float CenterChildrenVertically(Transform[] children, float padding, Transform parent)
		{
			return 0f;
		}

		public static float AlignChildrenVertically(this Transform t, float padding, bool downAlign)
		{
			return 0f;
		}

		private static float AlignChildrenVertically(Transform[] children, float padding, Transform parent, bool downAlign)
		{
			return 0f;
		}

		public static void SizeWidgetToChildren(this UIWidget w, bool recenter = false)
		{
		}

		private static void EncapsulateViewportVertices(Vector3[] vertices, Transform transform, ref Bounds bounds, ref bool init, Camera modelCamera)
		{
		}

		public static Bounds CalculateViewportBounds(this Transform t, Camera modelCamera)
		{
			return default;
		}

		public static void CenterInViewport(this Transform t, Camera modelCamera, Vector2 offset)
		{
		}

		public static void CenterInViewport(this Transform t, Camera modelCamera)
		{
		}

		private static void EncapsulateScreenVertices(Vector3[] vertices, Transform transform, ref Bounds bounds, ref bool init, Camera modelCamera)
		{
		}

		public static Bounds CalculateScreenBounds(this Transform t, Camera modelCamera)
		{
			return default;
		}

		public static void FitToWidget(this Transform t, UIWidget w, Camera modelCamera = null)
		{
		}

		public static void FitToWidget(this Transform t, UIWidget w, Bounds b, Camera modelCamera = null)
		{
		}

		public static void FitToWidget(this Transform t, Camera modelCamera, UIWidget widget, float zoom = 1f, int passes = 2)
		{
		}

		public static void FitHeightToWidget(this Transform t, UIWidget widget, Camera modelCamera = null, float zoom = 1f, int passes = 2)
		{
		}

		public static void OffsetToCenter(this Transform t)
		{
		}

		public static void FitWidthToWidget(this Transform t, UIWidget widget, Camera modelCamera = null, float zoom = 1f, int passes = 2)
		{
		}

		public static void CenterOnWidget(this Transform t, UIWidget widget, Camera modelCamera, Vector2 offset)
		{
		}

		public static void CenterOnWidget(this Transform t, UIWidget widget, Camera modelCamera)
		{
		}

		public static void CenterOnWidget(this Transform t, UIWidget widget)
		{
		}
	}
}
