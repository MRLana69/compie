using JetBrains.Annotations;
using UI.Generic;
using UnityEngine;

namespace UI.Popups
{
	public class PromoCodePopup : UIPopup
	{
		private enum PromoCodeButtonState
		{
			Active = 0,
			Inactive = 1,
			Loading = 2
		}

		[SerializeField]
		private ButtonPressedColorChange _buttonColorChanger;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UIInput _input;

		[SerializeField]
		private UILabel _codeInputLabel;

		[SerializeField]
		private UISprite _codeInputLabelIndicator;

		[SerializeField]
		private GameObject _errorBoxObject;

		[SerializeField]
		private UISprite _errorBoxSprite;

		[SerializeField]
		private UILabel _errorBoxLabel;

		[SerializeField]
		private UISprite _okButtonFillSprite;

		[SerializeField]
		private UISprite _okButtonOverlaySprite;

		[SerializeField]
		private GameObject _okButtonCheckmark;

		[SerializeField]
		private GameObject _okButtonSpinner;

		[SerializeField]
		private UITexture _charactersTexture;

		[SerializeField]
		private UIWidget _charactersGuide;

		private bool _textfieldClicked;

		private float _caretBlinkDuration;

		private const float COUNTDOWN_DURATION = 0.5f;

		private float _cachedOffset;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void BaseUISetup()
		{
		}

		protected override void Hide()
		{
		}

		protected override void Show()
		{
		}

		public void OnFindPromoCodeClicked()
		{
		}

		public void CheckInputField()
		{
		}

		private void SetButtonState(PromoCodeButtonState state)
		{
		}

		private void HandleError(int code)
		{
		}

		private void ResetPopupState()
		{
		}

		[UsedImplicitly]
		public void EntryFieldClicked()
		{
		}

		private void Update()
		{
		}

		private void UpdateTextfieldIndicator()
		{
		}

		private void FitCharactersTextureToGuide()
		{
		}
	}
}
