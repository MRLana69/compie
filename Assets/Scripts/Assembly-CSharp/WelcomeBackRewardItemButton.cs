using Info;
using UI.FreeStuff;
using UI.Generic.Layout;
using UI.Popups.WelcomeBackRewardPopupInternal;
using UI.Screens.RewardManagement;
using UnityEngine;

public class WelcomeBackRewardItemButton : MonoBehaviour
{
	public enum ItemState
	{
		FreeItem = 0,
		WatchAdForItem = 1
	}

	private const ItemState DEFAULT_STATE = ItemState.FreeItem;

	private WelcomeBackRewardItemPayload _payload;

	private VideoButtonPayload _videoButtonPayload;

	private ItemState _currentItemState;

	private Color _buttonNormalColor;

	private Color _buttonPressedColor;

	[SerializeField]
	private RewardForVideoButton _rewardForVideoButton;

	[SerializeField]
	private GameObject _itemButtonColliderGo;

	[SerializeField]
	private GameObject _stickerGo;

	[SerializeField]
	private GameObject _watchAdIconGo;

	[SerializeField]
	private UILabel _getLabel;

	[SerializeField]
	private UILabel _amountLabel;

	[SerializeField]
	private UILabel _stickerLabel;

	[SerializeField]
	private UISprite _itemIconSprite;

	[SerializeField]
	private HorizontalLayout _horizontalLayout;

	[SerializeField]
	private WelcomeBackRewardButtonManager _welcomeBackRewardButtonManager;

	[SerializeField]
	private ItemIconSetup[] _itemIconSetups;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void SetDefaultValues()
	{
	}

	private void CreateDefaultVideoButtonPayload()
	{
	}

	public void UpdateItemValues(WelcomeBackRewardItem newItem)
	{
	}

	public void Setup(WelcomeBackRewardItemPayload payload)
	{
	}

	private void Setup()
	{
	}

	private void SetupButtonColors()
	{
	}

	private void SetupItemIcon()
	{
	}

	private ItemIconSetup FindIconSetup(CelebrationRewardType itemType, UpgradeType upgradeType)
	{
		return null;
	}

	private void SetupVideoButtonPayload()
	{
	}

	private void UpdateLabels()
	{
	}

	private void UpdateButtonState()
	{
	}

	private void SetState(ItemState newItemState)
	{
	}

	private void ActivateRewardForVideoButton()
	{
	}

	public void OnClicked()
	{
	}

	private void GiveItem()
	{
	}

	public static void Log(object message)
	{
	}

	public static void LogWarning(object message)
	{
	}

	public static void LogError(object message)
	{
	}
}
