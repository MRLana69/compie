using SYBO.Components.UI;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoardActionButtonWidget : SkinnableItemActionButton
	{
		private const string UnlockFirstKey = "ui.boards.unlockFirst";

		[SerializeField]
		private ToggleButton _turnOnToggle;

		[SerializeField]
		private TextMeshProUGUI _lockedText;

		[SerializeField]
		private PriceDisplay _lockedPrice;

		[SerializeField]
		private Color _nextUnlockableColor;

		private HoverboardSystem _hoverboardSystem;

		protected override void Awake()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		private void HandleSelectedBoardChanged(AvailableBoard board)
		{
		}

		private void HandleBoardAdded(BoardUpgradeIdentifier boardUpgradeId, RewardOrigin origin)
		{
		}

		protected override string GetButtonType()
		{
			return null;
		}

		private void ShowUpgradeToggle()
		{
		}

		private void ShowLockedUpgradeBanner()
		{
		}

		protected override void OnSelectButtonPressed()
		{
		}

		public override void OnUpgradeButtonToggled(bool isOn)
		{
		}

		protected override IItemSkinIdentifier GetItemIdentifier()
		{
			return null;
		}
	}
}
