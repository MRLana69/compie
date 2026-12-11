using System.Collections.Generic;
using SYBO.Components.Pooling;
using UnityEngine;

namespace SYBO.RunnerCore.Entities
{
	public class EntityManager
	{
		private static Vector3 outOfBounds;

		private const float EntityCleanupDistance = 50f;

		private List<EntityController> _entities;

		private SpawnPool _entitySpawnPool;

		private List<EntityController> _despawnList;

		private Dictionary<EntityType, EntityController> _entityCache;

		public EntityManager(SpawnPool entityPool)
		{
		}

		public void CleanupEntities(float observerPositionZ)
		{
		}

		public void CleanupAllEntities()
		{
		}
	}
}
