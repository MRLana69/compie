using SYBO.Components.Pooling;
using UnityEngine;

namespace SYBO.Common
{
	public class UIElementSpawner : MonoBehaviour
	{
		[SerializeField]
		private Transform _elementsRoot;

		[SerializeField]
		private bool _useSpawnPool;

		[SerializeField]
		private bool _wipeOnDestroy;

		[SerializeField]
		private string _spawnPoolName;

		private SpawnPool _spawnPool;

		private void OnDestroy()
		{
		}

		private void PrepareSpawning()
		{
		}

		public T Spawn<T>(T prefab) where T : Component
		{
			return null;
		}

		public void Despawn(Transform instanceTransform)
		{
		}
	}
}
