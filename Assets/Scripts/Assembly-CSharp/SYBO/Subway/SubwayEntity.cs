using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.Entities;
using UnityEngine;

namespace SYBO.Subway
{
	public class SubwayEntity : CacheBehavior, IEntityProvider
	{
		[SerializeField]
		private EntityType _entityType;

		[SerializeField]
		private List<SubwayEntity> _linkedEntities;

		public EntityType EntityType => null;

		public CollisionDirectionForEntity CollisionDirections => CollisionDirectionForEntity.None;

		public virtual void Enable()
		{
		}

		public virtual void Disable()
		{
		}

		public virtual void Spawn()
		{
		}

		public virtual void Despawn()
		{
		}
	}
}
