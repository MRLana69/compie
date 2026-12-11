using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Powers
{
	[CreateAssetMenu]
	public class PowerConfigSet : ScriptableObject
	{
		[SerializeField]
		private IntReference _powerLevelVariable;

		[SerializeField]
		private PowerConfig[] _powerLevels;

		public PowerConfig GetPower()
		{
			return null;
		}

		public PowerConfig GetPowerAtLevel(int level)
		{
			return null;
		}
	}
}
