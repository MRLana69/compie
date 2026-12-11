using UnityEngine;

namespace SYBO.Subway
{
	public class TweenParameterSet<T>
	{
		public Transform Target;

		public float Duration;

		public AnimationCurve Curve;

		public T Value;
	}
}
