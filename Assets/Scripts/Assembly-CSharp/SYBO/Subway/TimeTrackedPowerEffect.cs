using SYBO.Common;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway
{
	public class TimeTrackedPowerEffect : PowerEffect
	{
		[SerializeField]
		private FloatVariable _durationVariable;

		public override void OnActivated()
		{
		}

		public override void OnUpdated()
		{
		}

		public override void OnDeactivated()
		{
		}
	}
}
