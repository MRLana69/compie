using UI.Popups;
using UI.Screens.RewardManagement;
using UnityEngine;

public class CelebrationTesterPopup : UIPopup
{
	[SerializeField]
	private SelectPopupButton _originPopupButton;

	[SerializeField]
	private SelectPopupButton _typePopupButton;

	[SerializeField]
	private SelectPopupButton _powerupPopupButton;

	[SerializeField]
	private SelectPopupButton _charPopupButton;

	[SerializeField]
	private SelectPopupButton _boardPopupButton;

	[SerializeField]
	private SelectPopupButton _trophyPopupButton;

	[SerializeField]
	private SelectPopupButton _awardPopupButton;

	[SerializeField]
	private SelectPopupButton _amountPopupButton;

	[SerializeField]
	private SelectPopupButton _topRunRankPopupButton;

	[SerializeField]
	private SelectPopupButton _themesPopupButton;

	[SerializeField]
	private UILabel _buttonLabel;

	[SerializeField]
	private GameObject _typeButton;

	[SerializeField]
	private GameObject _amountButton;

	[SerializeField]
	private GameObject _charButton;

	[SerializeField]
	private GameObject _boardsButton;

	[SerializeField]
	private GameObject _powerupButtons;

	[SerializeField]
	private GameObject _trrankButton;

	[SerializeField]
	private GameObject _awardButton;

	[SerializeField]
	private GameObject _trophyButton;

	[SerializeField]
	private GameObject _themesButton;

	[SerializeField]
	private UITable _buttonTable;

	private static CelebrationReward _currentCelebrationReward;

	protected override float screenOffset => 0f;

	private void Start()
	{
	}

	public override void ClosePopup()
	{
	}

	public void OriginSelected()
	{
	}

	public void TypeSelected()
	{
	}

	public void PowerupSelected()
	{
	}

	public void CharSelected()
	{
	}

	public void BoardSelected()
	{
	}

	public void OldTrophySelected()
	{
	}

	public void AwardSelected()
	{
	}

	public void NewAmountSelected()
	{
	}

	public void NewRankSelected()
	{
	}

	public void NewThemesSelected()
	{
	}

	public void ShowDebugCelebration()
	{
	}

	public void ToggleDebugCelebration()
	{
	}

	public static void RewardDebugCelebrationReward()
	{
	}
}
