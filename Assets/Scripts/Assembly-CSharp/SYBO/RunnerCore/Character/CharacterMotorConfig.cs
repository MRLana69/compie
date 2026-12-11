using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[CreateAssetMenu]
	public class CharacterMotorConfig : ScriptableObject
	{
		public float Gravity;

		public bool StickToGround;

		public float SkipHolesLookaheadDistance;

		public float InitialTargetSpeed;

		public float FinalTargetSpeed;

		public float TargetSpeedAccelerationDuration;

		public float LaneChangeDuration;

		public AnimationCurve LaneChangeXCurve;

		public bool JumpOnGroundedLaneChanges;

		public float MinimumTravelBeforeAllowingLaneChange;

		public bool AllowLaneChangingTowardsBoundaries;

		public float JumpHeight;

		public float AirJumpHeight;

		public float GroundedTimeExtensionForForgivingJumps;

		public float JumpDiveVelocityY;

		public float RollDuration;

		[SerializeField]
		private bool _endRollAutomatically;

		public float ColliderHeight;

		public float LowerImpactMaxHeight;

		public float UpperImpactMinHeight;

		public float FrontalImpactKnocbackDuration;

		public float FrontalImpactKnocbackDistance;

		public float FrontalImpactTimeoutDuration;

		public float LowerImpactHeightRatioThreshold;

		public float CornerImpactRegionDepthMin;

		public float CornerImpactRegionDepthMax;

		public float CornerImpactRegionWidth;

		public float SurfaceMaxUpwardsSpeed;

		public bool WallClimbEnabled;

		public float MaxWallClimpDistance;

		public float WallClimpFinishJumpHeight;

		public float WallClimpFinishJumpSpeed;

		public float WallClimpAcceleration;

		public float WallClimpTargetSpeed;

		public float WallClimpMaxZenithAngle;

		public float SpeedBoostMaxSpeed;

		public float SpeedBoostDeaccelerationDelay;

		public bool EndRollAutomatically => false;
	}
}
