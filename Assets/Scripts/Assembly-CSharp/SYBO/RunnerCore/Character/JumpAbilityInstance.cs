using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class JumpAbilityInstance : CharacterAbilityInstance, IJumpAbility
	{
		public int JumpLimit { get; private set; }

		public bool JumpLimitOn { get; private set; }

		public float JumpHeight { get; private set; }

		public bool JumpHeightOn { get; private set; }

		public float JumpHeightMultiplier { get; private set; }

		public bool JumpHeightMultiplierOn { get; private set; }

		public float AirJumpHeight { get; private set; }

		public bool AirJumpHeightOn { get; private set; }

		public AnimationCurve JumpCurveOverride { get; private set; }

		public bool JumpCurveOverrideOn { get; private set; }

		public JumpAbilityInstance(JumpAbility abilityBlueprint)
			: base(null)
		{
		}

		public JumpAbilityInstance(int jumpLimit, bool jumpLimitOn, float jumpHeight, bool jumpHeightOn, float jumpHeightMutliplier, bool jumpHeightMultiplierOn, float airJumpHeight, bool airJumpHeightOn, AnimationCurve jumpCurveOverride, bool jumpCurveOverrideOn, string id)
			: base(null)
		{
		}

		private void Initialize(int jumpLimit, bool jumpLimitOn, float jumpHeight, bool jumpHeightOn, float jumpHeightMutliplier, bool jumpHeightMultiplierOn, float airJumpHeight, bool airJumpHeightOn, AnimationCurve jumpCurveOverride, bool jumpCurveOverrideOn)
		{
		}
	}
}
