using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class JetpackCoinSpawner : Spawner
	{
		private const string MenuName = "JetpackCoinSpawner";

		[SerializeField]
		private SingleSpawner _spawner;

		[SerializeField]
		private float _coinYOffset;

		[SerializeField]
		private float _distanceBetweenCoins;

		[SerializeField]
		private int _coinsBetweenPathNodes;

		[SerializeField]
		private bool _debug;

		private HashSet<Transform> _spawnedTransforms;

		private Transform _coinParent;

		private MonoBehaviour _coroutineRunner;

		private float _position;

		private int _track;

		public SyboRandom SyboRandom { get; set; }

		public float FlightHeight { get; set; }

		public float Target { get; private set; }

		public override void Spawn(Vector3 position, Transform parent, MonoBehaviour coroutineRunner = null)
		{
		}

		public void Reset()
		{
		}

		public void SetTarget(float target, Transform parent)
		{
		}

		private IEnumerator SpawnInternal()
		{
			return null;
		}

		private int TrackTransition(int track)
		{
			return 0;
		}

		private void SpawnCoin(float track, float zPos, Transform parent)
		{
		}

		public void WorldReposition(float amount)
		{
		}

		public override void DrawGizmos(Vector3 position)
		{
		}
	}
}
