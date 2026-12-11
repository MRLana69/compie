using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[CreateAssetMenu]
	public class JumpAbility : CharacterAbilityBlueprint
	{
		[SerializeField]
		private ToggleInt _jumpLimit;

		[SerializeField]
		private ToggleFloat _jumpHeight;

		[SerializeField]
		private ToggleFloat _jumpHeightMultiplier;

		[SerializeField]
		private ToggleFloat _airJumpHeight;

		[SerializeField]
		private ToggleAnimationCurve _jumpCurveOverride;

		public ToggleInt JumpLimit => null;

		public ToggleFloat JumpHeight => null;

		public ToggleFloat JumpHeightMultiplier => null;

		public ToggleFloat AirJumpHeight => null;

		public ToggleAnimationCurve JumpCurveOverride => null;
	}
}
