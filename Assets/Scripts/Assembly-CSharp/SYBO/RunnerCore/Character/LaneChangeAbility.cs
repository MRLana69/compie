using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[CreateAssetMenu]
	public class LaneChangeAbility : CharacterAbilityBlueprint
	{
		[SerializeField]
		private ToggleFloat _laneChangingDuration;

		public ToggleFloat LaneChangeDuration => null;
	}
}
