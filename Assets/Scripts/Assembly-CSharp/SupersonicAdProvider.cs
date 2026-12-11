using System.Collections.Generic;
using Kiloo.Common.Ads;

public class SupersonicAdProvider : AbstractAdProvider
{
	public const string ID = "supersonic";

	private bool _addedListeners;

	private bool _videoWatched;

	private bool _isVideoCaching;

	public override string id => null;

	public override bool supportsMulticaching => false;

	public override List<AdType> adTypesWithClickCallbackSupport => null;

	protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
	{
	}

	protected override void OnInitialize(AdProviderConfiguration configuration)
	{
	}

	protected override void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
	{
	}

	protected override bool HasCachedVideo(string cacheID)
	{
		return false;
	}

	protected override void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
	{
	}

	protected override bool HasCachedInterstitial(string cacheID)
	{
		return false;
	}

	protected override void CacheInterstitial(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
	{
	}

	protected override void ShowInterstitial(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
	{
	}

	protected override void OnCacheTimeout(AdType adType, AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	private void Log(string message)
	{
	}
}
