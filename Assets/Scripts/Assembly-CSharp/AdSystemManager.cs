using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AppRefresh;
using Kiloo.Common.Ads;
using UnityEngine;

public class AdSystemManager : AdEventListenerAdapter
{
	public const string LAST_SHOWED_PROVIDER_SAVED_SUFFIX = "_(saved)";

	private const string ONLINE_SETTINGS_ALLOW_RECACHE_DURING_RUN_KEY = "allow_recache_during_run";

	private bool _isInitialized;

	private bool _showAllowed;

	private AdController _adController;

	private AdLocationInfo _currentlyShowingAdAtLocation;

	private readonly Dictionary<string, string> _lastShowedProviderPerSlot;

	private Dictionary<AdType, string> _lastShowedSlotsPerAdType;

	private ScreenOrientation _currentScreenOrientation;

	private Action _videoReward;

	private static AdSystemManager _instance;

	[CompilerGenerated]
	private static Action m_onAdSystemInitialized;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onWillShowVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onShowedVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onFinishedWatchingVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onFailedToShowVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onDismissedVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, bool> m_onCachedVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo> m_onFailedToCacheVideo;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onWillShowInterstitial;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onShowedInterstitial;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onFailedToShowInterstitial;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo, AdLocationInfo> m_onDismissedInterstitial;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo> m_onCachedInterstitial;

	[CompilerGenerated]
	private static Action<AdCacheSlotInfo> m_onFailedToCacheInterstitial;

	[CompilerGenerated]
	private static Action<string> m_onPriorityListWrapped;

	[CompilerGenerated]
	private static Action<string> m_onChangedProvider;

	public static bool isInitialized => false;

	public static event Action onAdSystemInitialized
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onWillShowVideo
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onShowedVideo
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onFinishedWatchingVideo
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onFailedToShowVideo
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onDismissedVideo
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

	public static event Action<AdCacheSlotInfo, bool> onCachedVideo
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

	public static event Action<AdCacheSlotInfo> onFailedToCacheVideo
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onWillShowInterstitial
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onShowedInterstitial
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onFailedToShowInterstitial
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

	public static event Action<AdCacheSlotInfo, AdLocationInfo> onDismissedInterstitial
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

	public static event Action<AdCacheSlotInfo> onCachedInterstitial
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

	public static event Action<AdCacheSlotInfo> onFailedToCacheInterstitial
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

	public static event Action<string> onPriorityListWrapped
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

	public static event Action<string> onChangedProvider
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

	private AdSystemManager()
	{
	}

	public static void CreateAdSystemManager()
	{
	}

	private void Initialize()
	{
	}

	private void AppHasRefreshed(RefreshType refreshType)
	{
	}

	public static bool IsCached(AdLocationInfo info)
	{
		return false;
	}

	private static void Cache()
	{
	}

	public static void Show(AdLocationInfo adLocationInfo, Action videoPayout = null)
	{
	}

	private void SkipVideoAd()
	{
	}

	private void ShowAd(AdLocationInfo adLocationInfo)
	{
	}

	public static string GetLastShowedProviderForCacheSlot(AdCacheSlotInfo cacheSlotInfo)
	{
		return null;
	}

	public static string GetLastPlayedCacheSlotID(AdType adType)
	{
		return null;
	}

	public static string GetCurrentProviderIDForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	public static string GetCurrentProviderTierForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	public static string GetHighestPriorityCachedProviderTierForSlot(AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	public static string GetNextProviderInWaterfall(AdLocationInfo adLocationInfo)
	{
		return null;
	}

	public static List<AdProviderInfo> GetProvidersForCacheSlot(AdCacheSlot adCacheSlot)
	{
		return null;
	}

	public static AdCacheSlotInfo GetAdCacheSlotInfoFromID(string adCacheSlotId)
	{
		return null;
	}

	public static bool GetAvailabilityForLocation(string locationID)
	{
		return false;
	}

	public static bool GetAvailabilityForCacheSlot(string cacheSlotId)
	{
		return false;
	}

	public static bool AreInterstitialsAllowed()
	{
		return false;
	}

	public static bool HasPriorityListWrapped(string cacheSlotId)
	{
		return false;
	}

	public static bool HaveAllCachePoolPriorityListsWrapped(AdLocationInfo currentAdLocationInfo)
	{
		return false;
	}

	public override void WillShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo cacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public override void CachedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
	{
	}

	public override void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	public override void ShowedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public override void FinishedWatchingVideo(string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public override void FailedToShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public override void DismissedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public override void ChangedProvider(AdType adType, AdProviderInfo newProviderInfo, string changedWaterfallID)
	{
	}

	public override void PriorityListWrapped(string waterfallID)
	{
	}

	private void HandleOnWillShowScreen(string screenName)
	{
	}

	private void GiveReward()
	{
	}

	private void ShowTransitionOverlay(AdType adType, AdLocationInfo adLocationInfo)
	{
	}

	private void ShowOverlay(AdType adType, AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	private void HideOverlay(AdType adType)
	{
	}

	private void DisableAudio()
	{
	}

	private void EnableAudio()
	{
	}

	private void SaveCurrentOrientation()
	{
	}

	private void ResetOrientationIfNeeded()
	{
	}

	private void LoadLastShowedProviders()
	{
	}

	private void UpdateLastShowedProviders(AdCacheSlotInfo adCacheSlotInfo, string providerID, string providerTier, bool shouldSave)
	{
	}

	private void UpdateLastShowedAdCacheSlots(AdType adType, AdCacheSlotInfo adCacheSlotInfo, bool shouldSave)
	{
	}

	public static string GetIdOfAdlocationBeingShown()
	{
		return null;
	}

	public static Dictionary<string, bool> GetDebugProviderListState(AdType adType)
	{
		return null;
	}

	public static List<AdProviderInfo> DebugGetProviderListForSlot(AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	public static string DebugGetCacheIdForProvider(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	public static void DebugShowAdOnSlot(AdCacheSlotInfo adCacheSlot, Action videoPayout = null)
	{
	}

	public static void DebugCacheAdOnSlot(AdCacheSlotInfo adCacheSlot)
	{
	}

	public static void DebugShowAdForProvider(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo, Action videoPayout = null)
	{
	}

	public static void DebugCacheAdForProvider(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlot)
	{
	}

	public static void ChangeToNextProviderDebug()
	{
	}

	public static void UpdateDebugPriorityListVersion(AdType adType)
	{
	}

	public static bool IsCachingDebug(AdCacheSlotInfo adCacheSlotInfo)
	{
		return false;
	}

	public static bool IsCachedDebug(AdCacheSlotInfo adCacheSlotInfo)
	{
		return false;
	}

	public static bool IsProviderCachingDebug(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
	{
		return false;
	}

	public static bool IsProviderCachedDebug(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
	{
		return false;
	}

	public static void DebugCache()
	{
	}
}
