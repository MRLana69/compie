using System;
using System.Collections.Generic;
using WeeklyHunt;

namespace Data.Save
{
	public class EventsSave : DataManager<EventsSave>
	{
		private static bool _willShowSMBAfterDailyChallenge;

		public static List<bool> hasLoggedWeeklyHuntPeriod
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string weeklyHuntProgressVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static WeeklyHuntProgressData weeklyHuntProgressData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static List<bool> requiredAlternativeHuntPrize
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string wordHuntDailyWord
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool wordHuntPayedOut
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static IntMask wordHuntUnlockedMask
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime wordHuntExpireTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static int wordHuntWordsInRow
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int wordHuntLastPayoutDayOfYear
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static TimeSpan wordHuntTimeLeft => default;

		public static bool willShowSMBAfterDailyChallenge
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static DateTime wordHuntExpireDeviceTime { get; set; }

		public static TimeSpan dailyWordDeviceTimeLeft => default;

		public static CharacterNameEventData characterNameEventData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static long lastEventID
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public static long lastTimeAnEventHasBeenTried
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public static long lastTimeAnEventWasStarted
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public static string lastEventItemID
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static long lastTimeEventPopupWasForceShown
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public static bool shouldRestoreItemAfterEvent
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
