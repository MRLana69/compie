using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class Curve : ScriptableObject
	{
		[SerializeField]
		private AnimationCurve _animationCurve;

		[SerializeField]
		private float _zScale;

		[SerializeField]
		private float _yScale;

		[SerializeField]
		private float _fixedLengthOffset;

		private float Width => 0f;

		private void OnEnable()
		{
		}

		private float GetHeighAt(float t)
		{
			return 0f;
		}

		private float GetZAt(float t, float width)
		{
			return 0f;
		}

		public Vector3 GetRelativePositionAt(float t)
		{
			return default;
		}

		public Vector3 GetRelativePositionAt(float t, float width)
		{
			return default;
		}

		private void CheckValues()
		{
		}

		internal void DrawGizmos(Vector3 basePosition)
		{
		}

		public Vector3 SpeedScaledPosition(float t, float scaleT, float speedModifier)
		{
			return default;
		}

		private float CurveScaleStartZ(float scaleT)
		{
			return 0f;
		}
	}
}
