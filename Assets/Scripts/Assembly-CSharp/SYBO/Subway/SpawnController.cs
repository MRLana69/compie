using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class SpawnController : ScriptableObjectSystem
	{
		[SerializeField]
		private bool _showDebugLogs;

		[SerializeField]
		private SpawnIDCollection _spawnIds;

		[SerializeField]
		private SpawnID _wordHuntSpawnID;

		[SerializeField]
		private SpawnID _characterWordHuntSpawnID;

		[SerializeField]
		private SpawnID _tokenSpawnID;

		[SerializeField]
		private SpawnID _mysteryPowerupID;

		private Dictionary<string, float> _lastSpawnZ;

		private List<SpawnLocation> _pendingLocations;

		private List<SpawnSetData> _activeSpawnSets;

		private SpawnSetData _debugSpawnSet;

		private SpawnID _forcedSpawn;

		private bool _canSpawnMysteryPowerup;

		private MainCharacterSystem _mainCharacterSystem;

		private CharactersManager _charactersController => null;

		private MainCharacterSystem MainCharacterSystem => null;

		public SpawnIDCollection SpawnIDs => null;

		public void ResetSpawnController()
		{
		}

		public void AddDebugSpawnSet(SpawnSetData debugSpawnSet)
		{
		}

		private void UpdateActiveSpawnSets()
		{
		}

		private void MergeToSpawnSet(List<SpawnSetData> toMerge, List<SpawnSetData> target)
		{
		}

		private void PurgeAnyInvalidBlockingSets()
		{
		}

		public void WorldReposition(float amount)
		{
		}

		public void RegisterSpawnLocation(SpawnLocation spawnLocation)
		{
		}

		public void NotifySpawnIDUsed(SpawnID spawnID, float z)
		{
		}

		public void ForceNextSpawn(SpawnID spawnID)
		{
		}

		public void UpdateSpawns()
		{
		}

		private void FillAllSpawnLocations()
		{
		}

		private bool TryActivateSpawnSet(SpawnSetData spawnSet)
		{
			return false;
		}

		private bool TryFillSpawnLocation(SpawnSetData spawnSet, SpawnLocation location)
		{
			return false;
		}

		private List<SpawnEntryData> GetValidEntries(SpawnSetData spawnSet, SpawnLocation location)
		{
			return null;
		}

		private EntryValidationState ValidateEntry(SpawnEntryData spawnEntry, SpawnLocation location)
		{
			return EntryValidationState.Valid;
		}

		private bool CanSpawnWordHunt()
		{
			return false;
		}

		private bool CanSpawnCharacterWordHunt()
		{
			return false;
		}

		private bool CanSpawnToken()
		{
			return false;
		}

		private bool CanSpawnMysteryPowerup()
		{
			return false;
		}

		public SpawnID PickSpawnIDFromEntries(List<SpawnEntryData> entries)
		{
			return null;
		}

		private float GetLastSpawnZ(string spawnID)
		{
			return 0f;
		}
	}
}
