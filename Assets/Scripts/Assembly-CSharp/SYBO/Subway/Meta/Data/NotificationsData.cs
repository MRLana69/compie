using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class NotificationsData
	{
		[Required]
		public DateTime WordHuntReminderTime;

		[Required]
		public DateTime DailyVideoReminderTime;

		[Required]
		public int TopRunReminderHours;

		[Required]
		public int InactivityReminderDays;

		[Required]
		public DateTime SeasonHuntStartReminderTime;

		[Required]
		public int SeasonHuntEndReminderHours;

		[Required]
		public DateTime EarliestReminderTime;

		[Required]
		public DateTime LatestReminderTime;

		[Required]
		public int DailyEventOffsetHours;

		public int PromotionLastCallOffsetHours;
	}
}
