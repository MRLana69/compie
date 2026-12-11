using System;
using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Entities;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.RunnerCore.Character
{
	public class CharacterMotorEvents : MonoBehaviour
	{
		[Serializable]
		public struct CollisionEventData
		{
			public Block Block;

			public EntityType EntityType;

			public HorizontalImpactType HorizontalImpact;

			public VerticalImpactType VerticalImpact;
		}

		[Serializable]
		public class CollisionEvent : UnityEvent<CollisionEventData>
		{
		}

		[Serializable]
		public struct JumpEventData
		{
			public bool IsUserTriggeredJump;
		}

		[Serializable]
		public class JumpEvent : UnityEvent<JumpEventData>
		{
		}

		public UnityEvent OnLand;

		public JumpEvent OnJumpStarted;

		public UnityEvent OnRollStarted;

		public UnityEvent OnRollFinished;

		public UnityEvent OnFallStarted;

		public UnityEventInt OnLaneChangeStarted;

		public UnityEvent OnLaneChangeFinished;

		public UnityEvent OnDiveStarted;

		public UnityEvent OnTeleportingStarted;

		public UnityEvent OnTeleportingFinished;

		public UnityEvent OnFlightStarted;

		public UnityEvent OnFlightFinished;

		public CollisionEvent OnLaneChangeFrontalImpact;

		public CollisionEvent OnFrontalImpact;

		public CollisionEvent OnLowerImpact;

		public CollisionEvent OnUpperImpact;

		public CollisionEvent OnSideImpact;
	}
}
