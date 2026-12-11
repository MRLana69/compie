using System.Collections.Generic;
using SYBO.Components.Analytics.Integration;

namespace Data.Save
{
	public class SyboAnalyticsSave : DataManager<SyboAnalyticsSave>
	{
		public static string syboAnalyticsUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string localSyboAnalyticsUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int syboAnalyticsCurrentSession
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int persistedSessionEventNumber
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int syboAnalyticsGamesSinceFlush
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static string syboAnalyticsPreviousClientVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string syboAnalyticsOperatingSystem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string syboAnalyticsDeviceID
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string syboAnalyticsOSLanguage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static DeviceInfo.PerformanceLevel syboAnalyticsPerformanceLevel
		{
			get
			{
				return DeviceInfo.PerformanceLevel.Low;
			}
			set
			{
			}
		}

		public static int syboAnalyticsGpuScore
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static string syboAnalyticsOnlineSettingsLocale
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<string, string> syboAnalyticsPendingOfferRewardToOfferIdMap
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<string, string> syboAnalyticsUnhandledAbTestData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static SampleState syboAnalyticsSampleState
		{
			get
			{
				return SampleState.Undefined;
			}
			set
			{
			}
		}

		public static string syboAggregatedDataString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool kilooAnalyticsHasLoggedSyboUserId
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool isSyboAnalyticsUserIdAssigned => false;

		public static void SyboAnalyticsAddUnhandledAbTestData(string testTag, int segmentIndex)
		{
		}

		public static void SyboAnalyticsClearUnhandledAbTestData()
		{
		}

		public static void SyboAnalyticsAddPendingOfferReward(string rewardAmount, long offerId)
		{
		}

		public static void SyboAnalyticsRemovePendingOffer(string rewardAmount)
		{
		}

		public static void SyboAnalyticsClearPendingOffers()
		{
		}

		public static Dictionary<string, string> SyboAnalyticsGetPendingOfferRewards()
		{
			return null;
		}
	}
}
