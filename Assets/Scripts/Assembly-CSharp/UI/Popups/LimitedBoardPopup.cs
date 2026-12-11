using Info;
using UI.Generic;
using UnityEngine;

namespace UI.Popups
{
	public class LimitedBoardPopup : UIPopup
	{
		[SerializeField]
		private GameObject _modelAnchor;

		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _staticPowerupLabel;

		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UISprite _powerIcon;

		[SerializeField]
		private UILabel _themeLimitedLabel;

		[SerializeField]
		private GameObject _themePower;

		[SerializeField]
		private UILabel _themePowerLabel;

		[SerializeField]
		private UIHoverboardThemeShifter _hoverboardThemeShifter;

		[SerializeField]
		private BoardSelectButton _boardSelectButtonPrefab;

		[SerializeField]
		private UIWidget _boardSelectButtonParent;

		protected BoardSelectButton _boardSelectButton;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerParent;

		private TimerHelper _timer;

		private const bool ALLOW_SIGNATURE_ANIMATIONS = false;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void InitializeSelectButton()
		{
		}

		private void InitializeTimer()
		{
		}

		private void UpdateUIElements()
		{
		}

		private void SetupThemeShifter()
		{
		}

		private void UpdateThemeShifter()
		{
		}

		private void BoardUnlocked(Boards.BoardId boardId)
		{
		}

		private void OnThemeActiveStateChanged(Hoverboard.BoardAbility boardAbility)
		{
		}

		private void ThemeButtonClicked(int index)
		{
		}

		private void UpdateDisplayedModelWithTheme(Boards.BoardId boardId, int themeIndex)
		{
		}

		private void ShowHoverboardInMenu(bool willUpdateAnimation, bool willAllowSignatureAnimation, Hoverboard.BoardAbility ability = Hoverboard.BoardAbility.None)
		{
		}

		private void LogFlurryEvent()
		{
		}

		private string GetStateString(bool state)
		{
			return null;
		}

		private void HidePopupIfNeeded()
		{
		}
	}
}
