using UnityEngine;

namespace SYBO.Subway
{
	public class DoubleCoinsPowerEffect : TimeTrackedPowerEffect
	{
		[SerializeField]
		private ActivePowerups _activePowerups;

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
