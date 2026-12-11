using System;
using System.Collections.Generic;
using Kiloo.Common.Ads;

public class AdSettingsProvider : IAdSettingsProvider
{
	private const char PRIORITY_LIST_PROVIDER_SEPARATOR = ',';

	private const char PRIORITY_LIST_PROVIDER_COMPONENTS_SEPARATOR = ':';

	private const char PRIORITY_LIST_PROVIDER_PRIORITY_WEIGHT_SEPARATOR = '_';

	private const char PRIORITY_LIST_PROVIDER_TIER_SEPERATOR = '_';

	private const char CACHE_ID_LIST_LINE_SEPERATOR = ',';

	private const char CACHE_ID_LIST_NAME_SEPERATOR = ':';

	private const char CACHE_ID_LIST_SLOT_ID_SEPERATOR = ';';

	private const string INTERSTITIAL_GRACE_PERIOD_KEY = "ads_grace_period";

	private const string NUMBER_OF_FAILS_FOR_EACH_PROVIDER = "number_of_fails_for_interstitial";

	private const string GLOBAL_TIME_BETWEEN_INTERSTITIALS_KEY = "global_time_between_interstitials";

	private const string LIMIT_PER_HOUR = "interstitials_limit_per_hour";

	private const string LIMIT_PER_DAY = "interstitials_limit_per_day";

	private const string LOCK_ON_TIME_LIMIT_KEY = "lock_on_time_limit_{0}";

	private const string CACHE_TIMEOUT_LIMIT_ADTYPE_KEY = "cache_timeout_limit_{0}";

	private const string CACHE_TIMEOUT_LIMIT_PROVIDER_KEY = "cache_timeout_limit_{0}_{1}";

	private const string AD_LOCATION_TIME_LIMIT_KEY = "ad_location_{0}_time_between_interstitials";

	private const string AD_LOCATION_AVAILABILITY_KEY = "ad_location_{0}_enabled";

	private const string AD_CACHE_SLOT_AVAILABILITY_KEY = "ad_cache_slot_{0}_enabled";

	private const string AD_LOCATION_WAIT_WHILE_CACHING_TIME_LIMIT_KEY = "ad_location_{0}_{1}_wait_caching_limit";

	private const string PRIORITY_LIST_VERSION_KEY = "prio_list_{0}_version";

	private const string PROVIDER_MINIMUM_DEVICE_VERSION_KEY = "provider_{0}_{1}_minimum_device_version";

	private const string WATERFALL_LOCATION_LIST_KEY = "{0}_list";

	private const string WATERFALL_ADTYPE_LIST_KEY = "default_{0}_list";

	private const string INTERSTITIAL_PROVIDER_CACHE_IDS = "{0}_interstitial_cache_ids";

	private const string INTERSTITIAL_PROVIDER_CACHE_IDS_RESTRICTED = "{0}_interstitial_cache_ids_restricted";

	private const string VIDEO_PROVIDER_CACHE_IDS = "{0}_video_cache_ids";

	private const string VIDEO_PROVIDER_CACHE_IDS_RESTRICTED = "{0}_video_cache_ids_restricted";

	private const uint DEFAULT_INTERSTITIAL_GRACE_PERIOD = 72000u;

	private const int DEFAULT_NUMBER_OF_FAILS_FOR_PROVIDER = 1;

	private const int DEFAULT_GLOBAL_TIME_BETWEEN_INTERSTITIALS = 10;

	private const int DEFAULT_LIMIT_PER_HOUR = 5;

	private const int DEFAULT_LIMIT_PER_DAY = 20;

	private const int DEFAULT_LOCK_ON_TIME_LIMIT_INTERSTITIAL = 72000;

	private const int DEFAULT_LOCK_ON_TIME_LIMIT_VIDEO = 72000;

	private const int DEFAULT_CACHE_TIMEOUT_LIMIT = 10;

	private const bool DEFAULT_AD_LOCATION_AVAILABILITY = false;

	private const bool DEFAULT_CACHE_SLOT_AVAILABILITY = true;

	private const int DEFAULT_AD_LOCATION_TIME_LIMIT = 10;

	private const int DEFAULT_AD_LOCATION_WAIT_WHILE_CACHING_TIME_LIMIT = 10;

	private const string DEFAULT_PRIORITY_LIST_VERSION = "notset";

	private Dictionary<AdType, string> _debugPriorityListVersion;

	private static List<AdProviderInfo> _allInterstitialProviders;

	private static List<AdProviderInfo> _allVideoProviders;

	private static List<string> _interstitialProviderIDs;

	private static List<string> _videoProviderIDs;

	private Dictionary<string, Dictionary<AdCacheSlotInfo, string>> _interstitialCacheIDs;

	private Dictionary<string, Dictionary<AdCacheSlotInfo, string>> _videoCacheIDs;

	private readonly Dictionary<string, bool> _debugVideoProviderListState;

	private readonly Dictionary<string, bool> _debugInterstitialProviderListState;

	private static readonly Dictionary<string, AdType> _mappedAdTypesForLocations;

	public virtual IList<AdProviderInfo> GetPriorityList(string waterfallID, AdType adType, AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	private bool TryGettingCacheIdDefinitionsFromOnlineSettings(AdType adType)
	{
		return false;
	}

	private bool IsCacheIdsLoadedForProviderWithAdType(string providerId, AdType adType)
	{
		return false;
	}

	private void TryGettingCacheIdsWithMobileDeviceTypeKey(string onlineSettingsKey)
	{
	}

	private bool HasCacheIdDefinitions(AdType adType)
	{
		return false;
	}

	private Dictionary<string, Dictionary<AdCacheSlotInfo, string>> GetCacheIdDefinitionsForAdType(AdType adType)
	{
		return null;
	}

	private static void ParseCacheIdDefinition(string onlineSettingsKey, IDictionary<string, Dictionary<AdCacheSlotInfo, string>> cacheIdDictionary, AdType adType)
	{
	}

	public virtual TimeSpan GetCacheTimeoutLimit(string providerID, AdType adType)
	{
		return default;
	}

	public virtual TimeSpan? GetTimeLimitForAdProvider(string providerID, AdType adType)
	{
		return null;
	}

	public virtual TimeSpan GetInterstitialShowInterval()
	{
		return default;
	}

	public virtual uint GetGracePeriodValue()
	{
		return 0u;
	}

	public virtual DateTime GetScheduledFirstInterstitialShowTime()
	{
		return default;
	}

	public virtual bool GetAvailabilityForLocation(string locationID)
	{
		return false;
	}

	public bool GetAvailabilityForCacheSlot(string adCacheSlotID)
	{
		return false;
	}

	public virtual bool AreInterstitialsAllowed()
	{
		return false;
	}

	public virtual int GetProviderWaitWhileCachingTimeLimit(string adLocationID, string providerID)
	{
		return 0;
	}

	public virtual bool TryGetProviderOverrideSupportedOnPlatform(AdType adType, string providerID, out string supportedDeviceVersion)
	{
		supportedDeviceVersion = null;
		return false;
	}

	public virtual bool OverrideInterstitialShowIntervalForLocation(string locationID, ref TimeSpan globalInterval)
	{
		return false;
	}

	public virtual Dictionary<AdCacheSlotInfo, string> GetCacheIDsForProviderTier(string providerTier, AdType adType)
	{
		return null;
	}

	public virtual Dictionary<AdCacheSlotInfo, List<string>> GetAllCacheIDsForProvider(string provider, AdType adType)
	{
		return null;
	}

	public virtual string GetCacheID(string adProviderTier, AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	public virtual string GetWaterfallID(string adLocationID)
	{
		return null;
	}

	public virtual string GetWaterfallID(AdType adType)
	{
		return null;
	}

	public virtual string GetLatestVersionForWaterfall(AdCacheSlot adCacheSlot)
	{
		return null;
	}

	public virtual string[] GetAdProvidersToInitialize()
	{
		return null;
	}

	private string[] GetAdColonyZoneIDs()
	{
		return null;
	}

	public virtual AdProviderConfiguration GetConfigurationForProvider(string providerID)
	{
		return null;
	}

	public virtual int GetFailCountTolerance(string adProvider, AdType adType)
	{
		return 0;
	}

	public virtual int GetMaxInterstitialImpressionsPerHour()
	{
		return 0;
	}

	public virtual int GetMaxInterstitialImpressionsPerDay()
	{
		return 0;
	}

	private static void CacheProviderIDs()
	{
	}

	private List<AdProviderInfo> GetDebugPriorityList(AdType adType)
	{
		return null;
	}

	public virtual void SetDebugPriorityListVersion(AdType adType, string value)
	{
	}

	private AdType? GetAdTypeForLocationID(string location)
	{
		return null;
	}

	private AdType? GetAdTypeForCacheSlotID(string cacheSlotId)
	{
		return null;
	}

	private List<string> GetProviderTierList(AdType adType)
	{
		return null;
	}

	private string GetProviderIdFromTier(string tier)
	{
		return null;
	}

	public Dictionary<string, bool> GetDebugProviderListState(AdType adType)
	{
		return null;
	}
}
