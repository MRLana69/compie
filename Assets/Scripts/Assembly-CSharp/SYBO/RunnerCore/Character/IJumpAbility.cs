using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public interface IJumpAbility
	{
		int JumpLimit { get; }

		bool JumpLimitOn { get; }

		float JumpHeight { get; }

		bool JumpHeightOn { get; }

		float JumpHeightMultiplier { get; }

		bool JumpHeightMultiplierOn { get; }

		float AirJumpHeight { get; }

		bool AirJumpHeightOn { get; }

		AnimationCurve JumpCurveOverride { get; }

		bool JumpCurveOverrideOn { get; }
	}
}
