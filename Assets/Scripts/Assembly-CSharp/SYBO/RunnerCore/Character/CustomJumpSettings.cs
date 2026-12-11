using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public struct CustomJumpSettings
	{
		public AnimationCurve HeightCurve;

		public float Speed;

		public float Height;

		public float Distance;

		public float ApexTime;

		public bool DisableDoubleTapDuringJump;

		public bool EnableFastDive;

		public bool DisallowJump;

		public bool IsUserTriggeredJump;
	}
}
