using SYBO.Components.Json;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class PickupSpawnMutator : Mutator
	{
		private SpawnSetData _spawnSetData;

		private const string SpawnSetKey = "spawnSet";

		public PickupSpawnMutator(string id, JsonDict mutatorData)
			: base(null)
		{
		}

		public override void OnEnable()
		{
		}

		public override void OnDisable()
		{
		}
	}
}
