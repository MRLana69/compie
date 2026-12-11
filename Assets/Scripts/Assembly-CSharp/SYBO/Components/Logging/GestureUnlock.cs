using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.Logging
{
	public class GestureUnlock : MonoBehaviour
	{
		public Vector2[] Gesture;

		public float InchWidth;

		public int Position;

		public Behaviour Target;

		public UnityEvent OnUnlock;

		private void Update()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		private Vector2 GetMouseScreenPosition()
		{
			return default;
		}

		private bool AtPosition(Vector2 input, Vector2 point)
		{
			return false;
		}

		private bool DistanceGreen(Vector2 input, Vector2 point1, Vector2 point2)
		{
			return false;
		}

		private static float DistancePointToLineSegment(Vector2 point, Vector2 a, Vector2 b)
		{
			return 0f;
		}
	}
}
