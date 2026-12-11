using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[CreateAssetMenu]
	public class RollAbility : CharacterAbilityBlueprint
	{
		[SerializeField]
		private ToggleFloat _diveSpeed;

		public ToggleFloat DiveSpeed => null;
	}
}
