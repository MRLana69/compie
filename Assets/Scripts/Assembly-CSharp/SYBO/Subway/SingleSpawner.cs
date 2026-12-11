using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class SingleSpawner : Spawner
	{
		private const string MenuName = "SingleSpawner";

		public Transform SpawnedTransform { get; private set; }

		public override void Spawn(Vector3 position, Transform parent, MonoBehaviour coroutineRunner = null)
		{
		}

		public override void DrawGizmos(Vector3 position)
		{
		}

		public override void DrawGizmosSelected(Vector3 position)
		{
		}
	}
}
