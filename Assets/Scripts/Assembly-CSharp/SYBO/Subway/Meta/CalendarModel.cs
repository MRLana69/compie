using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Models.Calendar;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class CalendarModel : ModelBase
	{
		public const string FilePath = "calendars.json";

		[DataMember]
		public Dictionary<string, CalendarInstanceData> CalendarInstances;

		[DataMember]
		public Dictionary<string, bool> AssignedCalendars;

		public override string Identifier => null;

		public override string FileName => null;

		public bool RemoveCalendar(string calendarId)
		{
			return false;
		}

		public bool TryAddCalendar(string calendarId, CalendarInstanceData instanceData)
		{
			return false;
		}

		public CalendarInstanceData GetById(string calendarID)
		{
			return null;
		}

		public void IncreaseWatchedAdsCount(CalendarInstanceData instance)
		{
		}

		public void SetRegularRewardState(CalendarInstanceData instance, int dayIndex, CalendarRewardStatus status, DateTime time)
		{
		}

		public bool SetMegaRewardState(CalendarInstanceData instance, CalendarRewardStatus status)
		{
			return false;
		}
	}
}
