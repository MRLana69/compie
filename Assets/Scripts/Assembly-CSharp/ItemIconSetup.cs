using System;
using Info;
using UI.Screens.RewardManagement;
using UnityEngine;

[Serializable]
public class ItemIconSetup
{
	private const string ICON_NAME_COINS = "icon_coin_large";

	private const string ICON_NAME_KEYS = "icon_key";

	private const string ICON_NAME_HOVERBOARD = "icon_hoverboard";

	private const string ICON_NAME_SCOREBOOSTER = "icon_upgrade_score_booster";

	private const string ICON_NAME_HEADSTART = "icon_upgrades_headstart2000_large";

	[SerializeField]
	private CelebrationRewardType _itemType;

	[SerializeField]
	private UpgradeType _upgradeType;

	[SerializeField]
	private int _iconHeight;

	[SerializeField]
	private float _iconYPosition;

	[SerializeField]
	private Vector3 _iconRotation;

	public CelebrationRewardType itemType => CelebrationRewardType._notset;

	public UpgradeType upgradeType => UpgradeType._notset;

	public void Activate(UISprite iconSprite)
	{
	}

	private void MakeSpritePixelPerfect(UISprite iconSprite)
	{
	}

	private string GetIconSpriteName()
	{
		return null;
	}

	private string GetPrizeIconSpriteNameForPowerUp(UpgradeType upgradeType)
	{
		return null;
	}
}
