using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class GeneralData
	{
		public const int EndRunGroupDefault = 0;

		public const int EndRunGroupPreInterstitial = 1;

		public const int EndRunGroupReRunInterstitial = 2;

		public const int EndRunGroupContinue = 3;

		[Required]
		public Dictionary<string, GlobalFallbackEntry> GlobalFallbackRewards;

		[Required]
		public RewardItemData[] NewProfileRewards;

		public int EndRunGroup;

		public bool TrackScreenShownEvent;

		public float DailyVideoPopupTimerThreshold;

		public int InterstitialGracePeriod;

		public int InterstitialGracePeriodInMinutes;

		public bool ForceTutorialHoverboardInteraction;

		public bool EnableNotEnoughKeysAds;

		public PickupDecorationEntry[] PickupDecorations;

		public MusicEntry[] AvailableMusic;

		public string AvailableMusicRelease;

		public bool TrackAssetLoadingEvents;

		public string[][] RegionTiers;

		public int HoursUntilSessionReset;

		public bool DataProtectionIOSSupport;

		public bool DataProtectionAndroidSupport;

		public bool DataFetchIOSSupport;

		public bool DataFetchAndroidSupport;

		public bool IsDataProtectionSupported()
		{
			return false;
		}

		public bool IsDataFetchSupported()
		{
			return false;
		}

		public int GetRegionTier(string region)
		{
			return 0;
		}

		public string GetMusicName(string key)
		{
			return null;
		}
	}
}
