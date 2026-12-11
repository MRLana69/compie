using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class MovingTrain : SubwayEntity
	{
		[SerializeField]
		private Chunk _chunk;

		[SerializeField]
		private Transform _pickups;

		[SerializeField]
		private float _speed;

		[SerializeField]
		private float _wagons;

		private TrainMaterialHelper _materialHelper;

		private CharacterMotor _characterMotor;

		private Vector3 _pickupOffset;

		private float _distance;

		private bool _showingGraphics;

		private TrainAudioSystem _trainAudioSystem;

		private MainCharacterSystem _mainCharacterSystem;

		public float Speed => 0f;

		public float Wagons => 0f;

		private void Awake()
		{
		}

		private void OnChunkGraphicsSpawnStarted(Chunk chunk)
		{
		}

		private void OnChunkGraphicsSpawned(Chunk chunk)
		{
		}

		private void OnChunkDespawned(Chunk chunk)
		{
		}

		private void Update()
		{
		}

		private void Displace()
		{
		}

		private void MovePickupsAway()
		{
		}
	}
}
