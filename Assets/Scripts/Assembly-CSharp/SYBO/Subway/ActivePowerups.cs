using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class ActivePowerups : ScriptableObject
	{
		public BoolVariable DoubleCoinsPowerupActive;

		public IntVariable HeadstartTier;

		public IntVariable ScoreBoosterTier;

		public void Reset()
		{
		}

		private void HandleScoreBoosterTierChanged(int newValue)
		{
		}
	}
}
