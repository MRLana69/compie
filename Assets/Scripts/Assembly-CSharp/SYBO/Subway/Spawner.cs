using UnityEngine;

namespace SYBO.Subway
{
	public abstract class Spawner : ScriptableObject
	{
		protected const string AssetMenu = "Subway/Spawning/Spawners/";

		[SerializeField]
		protected GameObject _prefab;

		[SerializeField]
		protected string _poolName;

		[SerializeField]
		protected bool _showGizmos;

		public abstract void Spawn(Vector3 position, Transform parent, MonoBehaviour coroutineRunner = null);

		public abstract void DrawGizmos(Vector3 position);

		public virtual void DrawGizmosSelected(Vector3 position)
		{
		}

		protected Transform SpawnItem(Vector3 position, Quaternion rotation, Transform parent)
		{
			return null;
		}
	}
}
