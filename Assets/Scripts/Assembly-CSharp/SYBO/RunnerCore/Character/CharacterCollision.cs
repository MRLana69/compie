using System.Collections.Generic;
using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Entities;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CharacterCollision : MonoBehaviour
	{
		private const float _frontalImpactThreshold = -0.8f;

		[SerializeField]
		private CharacterMotor _motor;

		[SerializeField]
		private CharacterMotorConfig _config;

		[SerializeField]
		private CharacterController _controller;

		private ImpactFrameState _impactFrameState;

		private List<ControllerColliderHit> _hitsThisFrame;

		public ImpactFrameState ImpactFrame => default;

		public List<ControllerColliderHit> Hits => null;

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

		public void ClearImpactFrame()
		{
		}

		public void UpdateLayers()
		{
		}

		private void OnControllerColliderHit(ControllerColliderHit hit)
		{
		}

		private bool CanGetOverEdge(float frontalTopEdgeY, float characterHeight, ref Vector3 position)
		{
			return false;
		}

		private void SetSideImpactDepth(float hitPointZ, float colliderSizeZ, float boundsMinZ, float boundsMaxZ)
		{
		}

		private void SetFrontalImpactOffset(float hitPointX, float boundsMinX, float boundsMaxX, CollisionDirectionForEntity collisionDirectionForEntity)
		{
		}

		private void SetUpperFrontalImpact(EntityType entityType, IEntityProvider entity)
		{
		}

		private void SetLowerFrontalImpact(EntityType entityType, float frontalTopEdgeY)
		{
		}

		private void SetFrontalImpact(EntityType entityType, Block block, IEntityProvider entity)
		{
		}
	}
}
