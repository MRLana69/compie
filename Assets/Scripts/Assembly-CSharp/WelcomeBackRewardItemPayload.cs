using System;
using Info;
using UI.Popups.WelcomeBackRewardPopupInternal;
using UI.Screens.RewardManagement;

public class WelcomeBackRewardItemPayload
{
	public int itemAmount { get; set; }

	public CelebrationRewardType itemType { get; set; }

	public UpgradeType upgradeType { get; set; }

	public bool requiresWatchingAdForItem { get; set; }

	public bool isOffer { get; set; }

	public int offerMultiplier { get; set; }

	public Action OnItemGiven { get; set; }

	public OnItemButtonClicked OnButtonClicked { get; set; }

	public int multipliedItemAmount => 0;

	public WelcomeBackRewardItemPayload()
	{
	}

	public WelcomeBackRewardItemPayload(WelcomeBackRewardItem item)
	{
	}

	public void UpdateItemValues(WelcomeBackRewardItem item)
	{
	}

	public void InvokeOnButtonClicked()
	{
	}

	public string DebugToString()
	{
		return null;
	}

	private string PropertyToString(string propertyName)
	{
		return null;
	}
}
