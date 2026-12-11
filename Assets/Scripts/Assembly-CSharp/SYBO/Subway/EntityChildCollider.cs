using SYBO.RunnerCore.Entities;
using UnityEngine;

namespace SYBO.Subway
{
	public class EntityChildCollider : MonoBehaviour, IEntityProvider
	{
		[SerializeField]
		private EntityType _entityType;

		[SerializeField]
		private CollisionDirectionForEntity _collisionDirections;

		public EntityType EntityType => null;

		public CollisionDirectionForEntity CollisionDirections => CollisionDirectionForEntity.None;

		private void OnValidate()
		{
		}

		private EntityType TryFetchEntityFromParent()
		{
			return null;
		}
	}
}
