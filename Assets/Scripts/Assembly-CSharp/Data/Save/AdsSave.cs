using System;
using System.Collections.Generic;
using Info.VideoRewardCooldowns;
using Kiloo.Common.Ads;

namespace Data.Save
{
	public class AdsSave : DataManager<AdsSave>
	{
		public static bool behavioralAdsAllowed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static DateTime scheduledFirstInterstitialShowTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static Dictionary<string, string> lastShowedProviders
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<AdType, string> lastShowedCacheSlots
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static InterstitialStats interstitialStats
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int currentIntroVideoAdPrizeIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentRandomVideoAdPrizeIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentVideoAdPrizeSeed
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int videosWatchedSinceDailyKeys
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static Cooldowns cooldowns
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
