using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Entities
{
	public class EntityController : CacheBehavior
	{
		public enum SpawnStateType
		{
			NotSpawned = 0,
			Spawned = 1,
			Despawning = 2,
			Despawned = 3
		}

		private List<UnityEngine.Object> _referencingObjects;

		private EntityManager _manager;

		private SpawnStateType _spawnState;

		[SerializeField]
		private EntityType[] _validConversionTypes;

		private Vector3 _cachedPosition;

		[NonSerialized]
		public EntityEvent OnSpawning;

		[NonSerialized]
		public EntityEvent OnSpawned;

		[NonSerialized]
		public EntityEvent OnDespawning;

		[NonSerialized]
		public EntityEvent OnDespawned;

		[NonSerialized]
		public EntityEvent OnEntityTypeChanged;

		public EntityType EntityType { get; private set; }

		public SpawnStateType SpawnState => SpawnStateType.NotSpawned;

		public EntityManager Manager => null;

		public Vector3 WorldPosition
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public void Setup(EntityManager manager)
		{
		}

		public void ConvertToType(EntityType newType)
		{
		}

		public void Spawn(EntityType type, Vector3 position)
		{
		}

		public void Despawn()
		{
		}

		public void AddReferenceObject(UnityEngine.Object reference)
		{
		}

		public void RemoveReferenceObject(UnityEngine.Object reference)
		{
		}

		public void ForceDespawnNow()
		{
		}
	}
}
