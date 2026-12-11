using System;
using System.Runtime.CompilerServices;
using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Entities;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CharacterMotor : MonoBehaviour
	{
		public struct LaneStateInfo
		{
			public bool IsChangingLane;

			public float LaneChangeElapsedTime;

			public float LaneChangeDuration;

			public float LaneChangeSpeedModifier;

			public float RunDistanceWhileLaneChanging;

			public int TargetLane;

			public float SourceLanePosition;

			public IEntityProvider EntityHitThisMove;

			public bool StartedOnRamp;

			public bool HadBoundaryImpact;
		}

		public struct RunStateInfo
		{
			public bool Grounded;

			public float GroundedDistance;

			public float TimeSinceGroundedLast;

			public float LastGroundedY;

			public bool StopRunningWhenGroundedNext;

			public bool CanAccelerateForward;

			public bool TouchingRamp;

			public float ForwardSpeedTarget;

			public int JumpCount;

			public float SpeedBoostTimer;

			public float ElapsedRunTime;

			public bool IsFlying;

			public float LandingPoint;

			public bool DisallowJump;
		}

		public const float MinimalVerticalSpeed = 0.01f;

		public const float LaneChangeThreshold = 0.01f;

		private const float kDefaultCapsuleHeight = 2.1f;

		private const float kRampRayDistance = 50f;

		[SerializeField]
		private CharacterMotorConfig _config;

		[SerializeField]
		private CharacterMotorEvents _events;

		[SerializeField]
		private CharacterMotorAbilities _abilities;

		[SerializeField]
		private CharacterCollision _collision;

		[SerializeField]
		private CharacterController _controller;

		[SerializeField]
		private EntityTypeReference _entityTypes;

		private RunStateInfo _runStateInfo;

		private LaneStateInfo _laneStateInfo;

		private ImpactFrameState _impactFrameState;

		private MotorState _currentState;

		private TutorialSystem _tutorialSystem;

		private int _surfaceLayerMask;

		public Vector3 Velocity;

		[CompilerGenerated]
		private Action<float> m_OnWorldRepositioned;

		public bool IsActive { get; set; }

		public float ForwardSpeedTarget
		{
			get
			{
				return 0f;
			}
			private set
			{
			}
		}

		public bool CanAccelerateForward
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsChangingLane
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Grounded => false;

		public bool IsInForgivingJumpTimebox => false;

		public bool IsAirJumping => false;

		public int JumpCount => 0;

		public bool IsFlying
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float LandingPoint
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool JumpDisallowed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float LastGroundedY => 0f;

		public Vector3 LastImpactVelocity => default;

		public EntityType LastGroundEntityType => null;

		public Block LastGroundBlock => null;

		public Vector3 WorldPlacerPosition => default;

		public Vector3 WorldBodyCenterPosition => default;

		public CharacterMotorConfig Config => null;

		public CharacterMotorEvents Events => null;

		public CharacterMotorAbilities Abilities => null;

		public CharacterCollision Collision => null;

		public MotorState CurrentState => null;

		public float ElapsedRunTime => 0f;

		public float SpeedModifier => 0f;

		public bool DisableBoundaryImpact { get; set; }

		public bool CanAccelerate => false;

		public bool DisableAcceleration { get; set; }

		public bool CanJump => false;

		public bool HasMultiJumpsRemaining => false;

		public bool ColliderEnable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public event Action<float> OnWorldRepositioned
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public T SwitchState<T>() where T : MotorState, new()
		{
			return null;
		}

		public void SwitchState(MotorState newState)
		{
		}

		public void StartMotor(float elapsedRunTime = 0f)
		{
		}

		public void ResetMotor(bool soft = false)
		{
		}

		private void ResetRunAndLaneStateInfo(float elapsedRunTime)
		{
		}

		public void Teleport(Vector3 rootPosition)
		{
		}

		public void WorldReposition(float amount)
		{
		}

		public bool Jump()
		{
			return false;
		}

		public bool Dive()
		{
			return false;
		}

		public void SetFastDive(bool fastDive)
		{
		}

		public void CancelRolling()
		{
		}

		private bool CanChangeLane(int direction)
		{
			return false;
		}

		private bool IsChangingLaneTowardsBoundary(int direction)
		{
			return false;
		}

		private void ForceBoundaryImpact(int direction)
		{
		}

		public void AbortLaneChange()
		{
		}

		public bool ChangeLane(int laneOffset)
		{
			return false;
		}

		public void ForceRelativeJump(float height)
		{
		}

		public void ForceJumpTo(float startZ, float startY, float height, float speed)
		{
		}

		public void ForceCustomJump(float height, AnimationCurve curve, bool incrementJumpCounter = true)
		{
		}

		public void ForceCustomJump(float startZ, float startY, CustomJumpSettings settings, bool incrementJumpCounter = true)
		{
		}

		public void Fly(float targetHeight, float duration, float flightSpeed, float heightAdjustTime)
		{
		}

		public void ExtendFlight(float targetHeight, float duration, float flightSpeed)
		{
		}

		public void AddSpeedBoost(float additive, float multiplier)
		{
		}

		public void SetFixedSpeedBoost(float targetSpeed)
		{
		}

		public void UpdateMovement()
		{
		}

		public SurfaceKind GetSurfaceKind()
		{
			return SurfaceKind.None;
		}

		public void AdjustSpeedTarget(float offset)
		{
		}

		public void UpdateForwardSpeedTarget()
		{
		}

		public void UpdateCollision()
		{
		}

		public void ShrinkColliders(bool shrink)
		{
		}

		public void UpdateLaneChangeSpeedModifier(Block block)
		{
		}

		public void AdjustVelocityToSurface(Vector3 surfaceNormal)
		{
		}

		public void CancelLaneChanging()
		{
		}

		private void SetLowColliderHeight()
		{
		}

		private void SetNormalColliderHeight()
		{
		}

		public void ApplyLaneChangeVelocity()
		{
		}

		public void StickToGround()
		{
		}

		public void UpdateGroundedInfo()
		{
		}

		public void NotifyLanding()
		{
		}

		public void MoveToNearestLane()
		{
		}

		public void ApplyGravity()
		{
		}

		public void AccelerateToTargetSpeed()
		{
		}

		public void StartKnockback()
		{
		}

		public bool CheckFalling()
		{
			return false;
		}

		public bool CheckFrontalImpact(ImpactFrameState impactState)
		{
			return false;
		}

		public bool CheckSideImpact(ImpactFrameState impactState)
		{
			return false;
		}

		private void NotifyLowerImpact(ImpactFrameState impactState)
		{
		}

		private void NotifySideImpact(HorizontalImpactType horizontalImpact, Block sideBlock, EntityType entityType)
		{
		}
	}
}
