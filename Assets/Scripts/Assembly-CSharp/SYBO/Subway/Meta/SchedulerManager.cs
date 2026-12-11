using System;
using System.Collections.Generic;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class SchedulerManager
	{
		private NextEventHandler _nextEventHandler;

		private Log _logger;

		public List<NextEventHandler.NextEventEntry> GetNextEvents()
		{
			return null;
		}

		public void Initialize()
		{
		}

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void HandleOnGameDataProcessed()
		{
		}

		private void ProcessEvents()
		{
		}

		public void ObserveTimeSlot(DateTime now, TimeSlotData data, ProfileModel profileModel)
		{
		}

		public void ObserveTimeSlot(string id, DateTime now, DateTime startTime, DateTime endTime, ProfileModel profileModel, bool isGameDataTime = true)
		{
		}

		public void Update()
		{
		}

		public TimeSlotStatus GetTimeSlotStatus(string timeSlotId)
		{
			return default;
		}

		public TimeSlotStatus GetTimeSlotStatus(TimeSlotData timeSlotData)
		{
			return default;
		}

		private TimeSlotStatus GetDerivedTimeSlotStatus(TimeSlotData timeSlotData, ProfileModel profile)
		{
			return default;
		}

		private TimeSlotStatus GetDailyTimeSlotStatus(DateTime now, DateTime startTime, TimeSpan duration, bool includePast = false)
		{
			return default;
		}

		private TimeSlotStatus GetWeeklyTimeSlotStatus(DateTime now, DateTime startTime, TimeSpan duration, bool includePast = false)
		{
			return default;
		}

		private TimeSlotStatus GetMonthlyTimeSlotStatus(DateTime now, DateTime startTime, TimeSpan duration, TimeRepetitionData repetitionData)
		{
			return default;
		}

		private TimeSlotStatus GetYearlyTimeSlotStatus(DateTime now, DateTime startTime, TimeSpan duration)
		{
			return default;
		}

		private TimeSlotStatus GetReccurrentTimeSlotStatus(DateTime now, DateTime startTime, TimeSpan duration, int occurrence, bool includePast = false)
		{
			return default;
		}

		public DateTime GetActualStartTime(TimeSlotData timeSlotData, bool isGameDataTime = true)
		{
			return default;
		}

		public DateTime GetActualStartTime(TimeSlotData timeSlotData, ProfileModel profile, bool isGameDataTime = true)
		{
			return default;
		}

		public TimeSlotStatus GetNextOccurrence(TimeSlotData timeSlotData)
		{
			return default;
		}

		public TimeSlotStatus GetNextOccurrence(DateTime now, TimeSlotData timeSlotData, ProfileModel profile, bool includeHappening = false, bool isGameDataTime = true)
		{
			return default;
		}

		public TimeSlotStatus GetNextOccurrence(DateTime now, TimeSlotData timeSlotData, ProfileModel profile, bool includeHappening = false)
		{
			return default;
		}

		public TimeSlotStatus GetNextOccurrence(DateTime now, TimeSlotData timeSlotData, bool includeHappening = false)
		{
			return default;
		}

		public TimeSlotStatus GetNextOcurrenceFromStartTime(DateTime now, DateTime startTime, TimeSlotData timeSlotData, bool includeHappening = false)
		{
			return default;
		}

		public TimeSlotStatus GetLatestOccurrence(DateTime now, TimeSlotData timeSlotData)
		{
			return default;
		}

		private bool TimeFrameHappening(DateTime now, DateTime startTime, DateTime endTime)
		{
			return false;
		}

		public bool IsHappening(TimeSlotStatus status)
		{
			return false;
		}

		public bool IsHappening(DateTime now, TimeSlotStatus status)
		{
			return false;
		}

		public bool IsHappening(TimeSlotData timeSlot)
		{
			return false;
		}

		public bool IsHappening(DateTime now, TimeSlotData timeSlot)
		{
			return false;
		}

		public bool IsHappening(DateTime startTime, DateTime endTime)
		{
			return false;
		}

		public bool IsHappening(DateTime now, DateTime startTime, DateTime endTime)
		{
			return false;
		}

		private DateTime GetEventStartTime(TimeSlotData timeSlotData, ProfileModel profile)
		{
			return default;
		}

		public long GetExpirationFromDuration(long durationMs, ModifierExpirationStrategy strategy)
		{
			return 0L;
		}
	}
}
