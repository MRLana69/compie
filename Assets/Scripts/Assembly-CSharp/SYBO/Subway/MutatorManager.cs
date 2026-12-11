using System.Collections.Generic;
using SYBO.Components.Json;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class MutatorManager
	{
		public const string MysteryMutatorId = "mysteryMutator";

		private Dictionary<string, Mutator> _mutators;

		public void AddMutator(MutatorData data)
		{
		}

		public void AddMutator(Mutator mutator)
		{
		}

		public bool IsMutatorActive(string id)
		{
			return false;
		}

		public bool IsMutatorActive(MutatorKind kind)
		{
			return false;
		}

		public void DisableAll()
		{
		}

		public static Mutator CreateMutator(MutatorData data)
		{
			return null;
		}

		private static SpeedMutator CreateSpeedMutator(string id, JsonDict mutatorSettings)
		{
			return null;
		}

		private static PickupSpawnMutator CreatePickupSpawnMutator(string id, JsonDict mutatorSettings)
		{
			return null;
		}
	}
}
