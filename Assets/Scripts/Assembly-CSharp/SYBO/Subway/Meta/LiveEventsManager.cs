using System;
using System.Collections.Generic;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class LiveEventsManager
	{
		private const int MegaJackpotOverrideIndex = 0;

		private const int SuperMegaJackpotOverrideIndex = 1;

		private Dictionary<string, LiveEventInstance> _eventsHappening;

		private Log _logger;

		public List<SpawnSetData> EventSpawnSets { get; private set; }

		public void FindEventsHappening(SubwayGameData gameData)
		{
		}

		public LiveEventInstance EventHappeningAt(DateTime time)
		{
			return null;
		}

		public IReadOnlyCollection<LiveEventInstance> GetEventsHappening()
		{
			return null;
		}

		public LiveEventInstance GetActiveDailyEvent()
		{
			return null;
		}

		public string GetLatestEventId()
		{
			return null;
		}

		private bool IsDailyEvent(string eventId)
		{
			return false;
		}

		public LiveEventData GetEventData(string eventId)
		{
			return null;
		}

		private RecurringLiveEventData GetCurrentOccurrenceData(string eventId)
		{
			return null;
		}

		public TimeSlotStatus GetTimeStatusForEvent(string eventId)
		{
			return default;
		}

		public string GetEventDisplayName(string eventId)
		{
			return null;
		}

		public bool IsEventSpawnID(SpawnID spawnID)
		{
			return false;
		}

		public bool IsProductEvent(string eventId)
		{
			return false;
		}

		public bool IsEventCharacter(CharacterData characterData, out string eventId)
		{
			eventId = null;
			return false;
		}

		protected bool IsEventAffectingContent(string eventId, TemporaryMultiplierType multiplierType, string contentId, string productId)
		{
			return false;
		}

		public string GetMainEventForCharacter(AvailableCharacter character)
		{
			return null;
		}

		public TemporaryMultiplierData GetEventCharacterMultiplierData(string eventId)
		{
			return null;
		}

		public string GetMainEventForBoard(AvailableBoard board)
		{
			return null;
		}

		public bool IsEventBoard(BoardData boardData)
		{
			return false;
		}

		public bool IsEventBoard(BoardData boardData, out string eventId)
		{
			eventId = null;
			return false;
		}

		public List<ProductData> GetProductsForEvent(string eventId)
		{
			return null;
		}

		public LootTableOverride GetMegaJackpotLootTableOverride(string eventId)
		{
			return null;
		}

		public LootTableEntryData GetMegaJackpotRewardEntry(string eventId)
		{
			return null;
		}

		public LootTableOverride GetSuperMegaJackpotLootTableOverride(string eventId)
		{
			return null;
		}

		public LootTableEntryData GetSuperMegaJackpotRewardEntry(string eventId)
		{
			return null;
		}
	}
}
