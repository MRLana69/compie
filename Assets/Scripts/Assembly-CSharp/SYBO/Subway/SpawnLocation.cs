using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SpawnLocation : SubwayEntity, IComparable<SpawnLocation>
	{
		[SerializeField]
		private Spawner _spawnerOverride;

		[SerializeField]
		private SpawnLocationGroup _spawnGroup;

		[SerializeField]
		private bool _debug;

		[SerializeField]
		private bool _alwaysDisableWhenFlyingOver;

		[SerializeField]
		private float _preserveWhenFlyoverDistance;

		private MainCharacterSystem _mainCharacterSystem;

		private SpawnController _spawnController;

		public SpawnLocationGroup SpawnGroup => SpawnLocationGroup.None;

		public bool HasBeenFilled { get; private set; }

		public Spawner Spawner { get; private set; }

		private bool IsWithinPreserveRange => false;

		private bool IsPlayerGonnaFlyOver => false;

		private void OnEnable()
		{
		}

		public override void Disable()
		{
		}

		public override void Spawn()
		{
		}

		public override void Despawn()
		{
		}

		private void HandleOnFlightStarted()
		{
		}

		public void FillSpawnLocation(Spawner spawner)
		{
		}

		private void RespawnAll()
		{
		}

		private void DespawnAll()
		{
		}

		private void OnDrawGizmos()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		public int CompareTo(SpawnLocation other)
		{
			return 0;
		}
	}
}
