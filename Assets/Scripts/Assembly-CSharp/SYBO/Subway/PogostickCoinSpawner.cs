using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class PogostickCoinSpawner : Spawner
	{
		private const string MenuName = "PogostickCoinSpawner";

		[SerializeField]
		private SingleSpawner _coinSpawner;

		[SerializeField]
		private PogostickPickupConfig _config;

		[SerializeField]
		private float _coinYOffset;

		[SerializeField]
		private float _coinZStartOffset;

		[SerializeField]
		private float _coinZEndOffset;

		[SerializeField]
		private int _coinRows;

		[SerializeField]
		private float _powerupZOffset;

		private Vector3 _startPos;

		private Transform _parent;

		private SpawnController _spawnController;

		public List<Transform> SpawnedTransforms { get; private set; }

		public override void Spawn(Vector3 position, Transform parent, MonoBehaviour coroutineRunner = null)
		{
		}

		private void SpawnCoinCurves()
		{
		}

		private void SpawnPowerup()
		{
		}

		public override void DrawGizmos(Vector3 position)
		{
		}
	}
}
