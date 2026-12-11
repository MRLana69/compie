using System;
using System.Collections.Generic;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class NotificationsScheduler
	{
		private enum AlternatingNotificationKind
		{
			FreeStuff = 0,
			FreeEventCoins = 1,
			FlashDeals = 2
		}

		private DeviceNotificationsManager _manager;

		private const int DailyEventPriority = 99;

		private const int WordHuntPriority = 0;

		private const int FreeDailyGiftPriority = 10;

		private const int FlashDealsPriority = 10;

		private const int FreeEventCoinsPriority = 10;

		private const int TopRunPriority = 30;

		private const int InactivityPriority = 100;

		private const int SeasonHuntStartPriority = 70;

		private const int TokensLeftPriority = 71;

		private const int PromotionPriority = 5;

		private const int DailyVideoPriority = 15;

		private const int CalendarRewardsPriority = 45;

		private const int CalendarMegaRewardsPriority = 69;

		private const int NewCalendarPriority = 65;

		private const int SpendEventCurrencyPriority = 80;

		private const int CollectEventCurrencyPriority = 9;

		private const int ChallengeEndPriority = 58;

		private const int ChallengeStartPriority = 67;

		private const int ChallengeLivePriority = 57;

		private const int NumDaysLookahead = 7;

		private const int MaxDailyNotifications = 4;

		private const int SeasonHuntTokenNotificationThreshold = 30;

		private const int SeasonEndWarningHours = 60;

		private const int NumCollectECToSchedule = 3;

		private NotificationsData NotificationsData => null;

		public NotificationsScheduler(DeviceNotificationsManager manager)
		{
		}

		public void ScheduleNotifications()
		{
		}

		private void ScheduleDailyEventNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleWordHuntNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleTopRunNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleInactivityNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleSeasonHuntNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void SchedulePromotionNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleDailyVideoNotification(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleCalendarNotification(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void TryToEnqueue(DateTime now, List<LocalNotification> queue, string text, DateTime deliveryTime, int priority)
		{
		}

		private void ScheduleChallengeNotification(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private void ScheduleAlternatingNotifications(DateTime now, List<LocalNotification> notificationsQueue)
		{
		}

		private LocalNotification GetFreeStuffNotifications(DateTime now, DateTime deliveryTime)
		{
			return null;
		}

		private LocalNotification GetFreeEventCoinsNotification(DateTime deliveryTime)
		{
			return null;
		}

		private LocalNotification GetFreeEventsCoinsNotificationFrom(DateTime deliveryTime, List<ScheduledPromotionData> promotions)
		{
			return null;
		}

		private LocalNotification GetFlashDealsNotification(DateTime deliveryTime)
		{
			return null;
		}

		private void SortAndScheduleNotifications(DateTime now, List<LocalNotification> notifications)
		{
		}

		private int SortByPriority(LocalNotification x, LocalNotification y)
		{
			return 0;
		}

		private string GetDailyEventNotificationText(LiveEventInstance liveEventInstance, DateTime deliveryTime)
		{
			return null;
		}

		private DateTime CreateDeliveryTime(DateTime deliveryTime)
		{
			return default;
		}

		private DateTime ClampDeliveryTime(DateTime deliveryTime)
		{
			return default;
		}

		private DateTime ClampDeliveryTime(DateTime deliveryTime, DateTime earliest, DateTime latest)
		{
			return default;
		}
	}
}
