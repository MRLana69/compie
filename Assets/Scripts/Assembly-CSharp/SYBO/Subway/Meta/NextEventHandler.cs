using System;
using System.Collections.Generic;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class NextEventHandler
	{
		public class NextEventEntry
		{
			public DateTime NextChange;

			public TimeSlotData MainTimeSlotData;

			public Dictionary<string, TimeSlotData> TimeSlotData;
		}

		private const int SecondsBetweenUpdates = 1;

		private List<NextEventEntry> _expiredEntriesTemp;

		private TimeSpan _updateCycleTime;

		private DateTime _lastCheck;

		public List<NextEventEntry> NextEventEntries;

		private Log _logger;

		public NextEventHandler(Log logger)
		{
		}

		public void Update()
		{
		}

		public void Register(DateTime now, TimeSlotData timeSlotData, ProfileModel profileModel, bool isGameDataTime = true)
		{
		}

		private void CheckForTimeSlotExpiration(DateTime now)
		{
		}

		private void SortEntries()
		{
		}

		private DateTime ComputeNextChange(DateTime now, TimeSlotData timeSlotData, ProfileModel profile, bool isGameDataTime = true)
		{
			return default;
		}
	}
}
