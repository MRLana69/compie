using System;
using System.Runtime.CompilerServices;

namespace Info
{
	public static class EarnCoinsData
	{
		public enum Id
		{
			FacebookKiloo = 0,
			FacebookSybo = 1,
			TwitterKiloo = 2,
			TwitterSybo = 3,
			YoutubeKiloo = 4,
			YoutubeSybo = 5,
			Review = 6,
			AdColony = 7,
			VideoAdCycle = 8,
			FacebookLogin = 9,
			FacebookWeeklyGift = 10,
			RewardForVideo = 11,
			CustomLink = 12
		}

		public enum Type
		{
			OpenURL = 0,
			VideoAd = 1,
			ClaimReward = 2
		}

		public enum Repeatability
		{
			Once = 0,
			OncePerVersion = 1,
			Forever = 2
		}

		public class EarnCurrencyProfile
		{
			public Id id;

			public Type type;

			public Repeatability repeatability;

			public int defaultAmountOfCoins;

			public string customIdentifier;

			public string title;

			public string buttonString;

			public string url;

			public int GetAmountOfCoins()
			{
				return 0;
			}
		}

		private const string ONLINESETTINGS_VIDEOADS_DEFAULTREWARD_KEY = "videoads_defaultreward";

		public static readonly EarnCurrencyProfile[] socialProfiles;

		public static readonly EarnCurrencyProfile facebookGift;

		public static readonly EarnCurrencyProfile[] profiles;

		[CompilerGenerated]
		private static Action<string, int> m_OnRewardURLOpened;

		private static bool isVideoAddsSupported => false;

		public static event Action<string, int> OnRewardURLOpened
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static EarnCurrencyProfile[] GetOnlineSettingsLinks()
		{
			return null;
		}

		public static bool ShouldShowInGUI(int profileIndex)
		{
			return false;
		}

		public static bool ShouldShowInGUI(EarnCurrencyProfile profile)
		{
			return false;
		}

		public static int GetNumberOfDisplayedNonOfferEarners()
		{
			return 0;
		}

		public static void Trigger(int profileIndex)
		{
		}

		public static void Trigger(EarnCurrencyProfile profile)
		{
		}
	}
}
