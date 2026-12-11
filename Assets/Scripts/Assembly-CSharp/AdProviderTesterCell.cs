using Kiloo.Common.Ads;
using UnityEngine;

public class AdProviderTesterCell : MonoBehaviour
{
	[SerializeField]
	private UILabel _providerName;

	[SerializeField]
	private GameObject _cachedIcon;

	[SerializeField]
	private GameObject _cachingIcon;

	[SerializeField]
	private GameObject _noFillIcon;

	private AdProviderInfo _adProviderInfo;

	private AdCacheSlotInfo _adCacheSlotInfo;

	private const string MAIN_TEXT_COLOR = "[004A80FF]";

	private const string SECONDARY_TEXT_COLOR = "[0374A5FF]";

	private string _cacheID;

	public void Init(AdProviderInfo providerInfo, AdCacheSlotInfo adCacheSlotInfo, string cacheID)
	{
	}

	public void Cache()
	{
	}

	public void Show()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnCacheStateChanged(string waterfallId)
	{
	}

	private void OnCacheStateChanged(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	private void OnCacheStateChanged(AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	private void OnCacheStateChanged(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
	{
	}

	private void UpdateStatusLabel(AdProviderInfo adProviderInfo)
	{
	}

	private string GetProviderIDForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	private void GiveDebugReward()
	{
	}
}
