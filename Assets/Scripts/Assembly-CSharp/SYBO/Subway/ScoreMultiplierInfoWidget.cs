using UnityEngine;

namespace SYBO.Subway
{
	public class ScoreMultiplierInfoWidget : MonoBehaviour
	{
		[SerializeField]
		private AddedMultiplierWidget _multiplier;

		public virtual void SetData(AddedScoreMultiplier multiplierObject)
		{
		}
	}
}
