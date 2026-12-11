using SYBO.Common;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway.Meta
{
	[EasyScriptableObject]
	public class UpgradeSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private PowerupUpgradeSet _jetpackUpgradeSet;

		[SerializeField]
		private PowerupUpgradeSet _superSneakersUpgradeSet;

		[SerializeField]
		private PowerupUpgradeSet _magnetUpgradeSet;

		[SerializeField]
		private PowerupUpgradeSet _doubleScoreUpgradeSet;

		private PowerupUpgradeSet[] _allSets;

		public override void Initialize()
		{
		}

		public PowerConfig GetJetpackPower()
		{
			return null;
		}

		public PowerConfig GetSuperSneakersPower()
		{
			return null;
		}

		public PowerConfig GetMagnetPower()
		{
			return null;
		}

		public PowerConfig GetDoubleScorePower()
		{
			return null;
		}

		public PowerConfigSet GetPowerConfigSet(string powerupId)
		{
			return null;
		}

		private PowerConfig GetPowerAtCurrentLevel(PowerupUpgradeSet upgradeSet)
		{
			return null;
		}
	}
}
