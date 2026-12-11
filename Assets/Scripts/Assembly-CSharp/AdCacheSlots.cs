using System.Collections.Generic;
using Kiloo.Common.Ads;

public static class AdCacheSlots
{
	public static readonly AdCacheSlotInfo UNDETERMINED_SLOT;

	public static readonly AdCacheSlotInfo POOL1_VIDEOS;

	public static readonly AdCacheSlotInfo POOL2_VIDEOS;

	public static readonly AdCacheSlotInfo POOL1_INTERSTITIALS;

	public static ICollection<AdCacheSlotInfo> adCacheSlots;

	private static AdCacheSlotInfo NewAdCacheSlot(string id, AdType type)
	{
		return null;
	}

	public static AdCacheSlotInfo GetCacheSlotForIndex(AdType adType, int index)
	{
		return null;
	}
}
