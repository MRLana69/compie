using UnityEngine;

namespace SYBO.Subway
{
	public class PlusTenScoreMultiplierPowerEffect : TimeTrackedPowerEffect
	{
		[SerializeField]
		private int _mysteryPowerupMultiplierValue;

		[SerializeField]
		private bool _debug;

		public override void OnActivated()
		{
		}

		public override void OnDeactivated()
		{
		}
	}
}
