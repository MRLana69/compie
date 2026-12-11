using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using SYBO.Ads.Interstitial;
using SYBO.Ads.Services;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class AdPlacementsManager
	{
		private const int UNCAPPED = -1;

		private const int ALWAYS_CAPPED = 0;

		private static readonly AdPlacementOptionsId[] MultiplierVideoPlacementIds;

		private int _dailyVideoFixedPrizesCount;

		private RewardItemData[] _dailyVideoLootableEntries;

		private AdPlacementsViews _adPlacementsSessionViews;

		private Dictionary<InterstitialLocation, AbstractInterstitial> _interstitialStatus;

		[CompilerGenerated]
		private Action<string> m_OnRewardedAdRequested;

		[CompilerGenerated]
		private Action<string> m_OnInterstitialRequested;

		[CompilerGenerated]
		private Action<string> m_OnAdVisualizationFinished;

		[CompilerGenerated]
		private Action m_OnDailyVideoWatched;

		private Log _logger;

		public int DailyVideoFixedPrizesCount => 0;

		private int DailyVideoRewardsToPreload => 0;

		public event Action<string> OnRewardedAdRequested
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

		public event Action<string> OnInterstitialRequested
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

		public event Action<string> OnAdVisualizationFinished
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

		public event Action OnDailyVideoWatched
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

		public void Initialize()
		{
		}

		public void RequestRewardedVideo(string placement, RequestType requestType, CancellationTokenSource tokenSource, Action<AdResponse> adResponse, bool notify)
		{
		}

		public void PrepareInterstitials(InterstitialLocation[] locations, IInterstitialListener listener)
		{
		}

		public int GetDailyVideoEndRunCap()
		{
			return 0;
		}

		public bool HasDailyVideoFixedPrizeLeft()
		{
			return false;
		}

		private void OnProfileLoaded(ProfileModel profile)
		{
		}

		private void HandleOnGameDataProcessed()
		{
		}

		public void NotifyRewardedAdShown(AdPlacementData data)
		{
		}

		public AdPlacementData GetAdPlacementByPlacementId(string placementId)
		{
			return null;
		}

		public AdPlacementData GetAdPlacementData(AdPlacementOptionsId option)
		{
			return null;
		}

		public InterstitialPlacementData GetInterstitialPlacement(string placementId)
		{
			return null;
		}

		public void AddRewardFromAd(AdPlacementData data)
		{
		}

		public void AddRewardFromAd(RewardItemData reward)
		{
		}

		public RewardItemData GetNextVideoReward(AdPlacementData data)
		{
			return null;
		}

		public bool IsRewardedAdCapped(AdPlacementOptionsId id)
		{
			return false;
		}

		public bool IsAdPlacementCapped(string adPlacementId)
		{
			return false;
		}

		public bool IsAdPlacementCapped(BaseAdPlacementData data)
		{
			return false;
		}

		public int GetSessionViews(string id)
		{
			return 0;
		}

		public void AddSessionVisualization(string id)
		{
		}

		public void ResetSessionVisualization(string id)
		{
		}

		public void HandleDailyVideoWatchedSuccessfully(RewardItemData reward)
		{
		}

		public int GetNextDailyVideoIndex()
		{
			return 0;
		}

		private int GetDailyVideoFixedPrizes()
		{
			return 0;
		}

		private void SetNextDailyVideoRewardIndex()
		{
		}

		public RewardItemData[] GetPreloadedDailyVideoRewards()
		{
			return null;
		}

		private void EnsureVideoRewardsAreReady()
		{
		}

		private RewardItemData GetNextDailyVideoReward()
		{
			return null;
		}

		private void ResetAdPlacementsCap()
		{
		}

		public AdPlacementData GetAdPlacementForMultiplier(int multiplierIndex)
		{
			return null;
		}

		public bool IsRviEnabled(AdPlacementOptionsId id)
		{
			return false;
		}

		public bool IsRviEnabled(AdPlacementData data)
		{
			return false;
		}

		public bool ShouldShowInterstitial(string placementId)
		{
			return false;
		}

		public InterstitialsGlobalCapData GetInsterstitialGlobalCapData()
		{
			return null;
		}

		public bool ShouldShowInterstitial(InterstitialPlacementData placement)
		{
			return false;
		}
	}
}
