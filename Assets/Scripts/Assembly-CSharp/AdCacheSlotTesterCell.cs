using Kiloo.Common.Ads;
using UnityEngine;

public class AdCacheSlotTesterCell : MonoBehaviour
{
	[SerializeField]
	private UILabel _statusLabel;

	[SerializeField]
	private GameObject _successIcon;

	private AdCacheSlotInfo _adCacheSlotInfo;

	private const string MAIN_TEXT_COLOR = "[004A80FF]";

	private const string SECONDARY_TEXT_COLOR = "[0374A5FF]";

	public void Init(AdCacheSlotInfo adCacheSlotInfo)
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

	private void UpdateStatusLabel(AdCacheSlotInfo adSlotInfo)
	{
	}

	private string GetProviderTierForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
	{
		return null;
	}

	private void GiveDebugReward()
	{
	}
}
