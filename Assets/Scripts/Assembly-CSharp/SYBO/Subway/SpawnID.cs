using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class SpawnID : ScriptableObject
	{
		[SerializeField]
		private SingleSpawner _spawner;

		public SingleSpawner Spawner => null;
	}
}
