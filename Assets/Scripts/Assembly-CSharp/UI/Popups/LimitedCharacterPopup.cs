using System.Collections.Generic;
using Info;
using SYBO.Subway.Info;
using UI.Generic;
using UnityEngine;

namespace UI.Popups
{
	public class LimitedCharacterPopup : UIPopup
	{
		[SerializeField]
		private GameObject _characterAnchor;

		[SerializeField]
		private UILabel _nameTitle;

		[SerializeField]
		private UILabel _nameSubTitle;

		[SerializeField]
		private UICharacterThemeShifter _characterThemeShifter;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerParent;

		private TimerHelper _timer;

		[SerializeField]
		private CharacterSelectButton _characterSelectButtonPrefab;

		[SerializeField]
		private UIWidget _characterSelectButtonParent;

		protected CharacterSelectButton _characterSelectButton;

		private List<string> _boughtThemeNames;

		private bool _characterWasBought;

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

		private void LogFlurryEvent()
		{
		}

		private string GetThemeNameForAnalytics(Outfit theme)
		{
			return null;
		}

		private string GetStateString(bool state)
		{
			return null;
		}

		private void OnThemeButtonClicked(int index)
		{
		}

		private void HidePopupIfNeeded()
		{
		}

		private void InitializeTimer()
		{
		}

		private void InitializeSelectButton()
		{
		}

		private void UpdateThemeShifter(Characters.CharacterId charId, int index)
		{
		}

		private void UpdateUIElements()
		{
		}

		private void UpdateSelectedCharacter()
		{
		}

		private void UpdateCharacterSticker(Characters.CharacterId charId, int index)
		{
		}

		private void OnCharacterUnlocked(Characters.CharacterId charId, int version)
		{
		}
	}
}
