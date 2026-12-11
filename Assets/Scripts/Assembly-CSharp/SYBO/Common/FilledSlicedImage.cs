using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	public class FilledSlicedImage : Image
	{
		public enum FilledSlicedMethod
		{
			Horizontal = 0,
			Vertical = 1
		}

		private static readonly Vector2[] _verticesScratch;

		private static readonly Vector2[] _UVScratch;

		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		private void GenerateFilledSlicedSprite(Rect drawingDimensions, float fillAmount, VertexHelper vh)
		{
		}

		private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
		{
			return default;
		}

		private void AdjustSlicedFilledSprite(int axis, float filledSize, float totalSize, Vector4 outer, Vector4 inner, Vector4 border, out int segmentStart, out int segmentEnd)
		{
			segmentStart = default;
			segmentEnd = default;
		}

		private void GenerateFilledSlicedSprite(int axis, int segmentStart, int segmentEnd, VertexHelper vh)
		{
		}

		private void GenerateFilledSprite(Rect drawingDimensions, float fillAmount, VertexHelper vh)
		{
		}

		private void AdjustSimpleFill(ref Vector4 v, ref Vector4 uv, float fillAmount)
		{
		}

		private void AddQuad(VertexHelper vh, Vector2 posMin, Vector2 posMax, Color32 color, Vector2 uvMin, Vector2 uvMax)
		{
		}
	}
}
