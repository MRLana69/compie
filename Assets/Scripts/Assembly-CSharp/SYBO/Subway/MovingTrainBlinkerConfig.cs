using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class MovingTrainBlinkerConfig : ScriptableObject
	{
		public AnimationCurve Animation;

		public float Duration;

		public int Loops;
	}
}
