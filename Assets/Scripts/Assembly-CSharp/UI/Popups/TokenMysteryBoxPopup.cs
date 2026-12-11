using System.Collections.Generic;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Popups
{
	public class TokenMysteryBoxPopup : UIPopup
	{
		[SerializeField]
		private GameObject _tokenMysteryBoxPrefab;

		[SerializeField]
		private GameObject _tokenSpinnerPrefab;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UILabel _freeStickerLabel;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UISprite _freeSticker;

		[SerializeField]
		private UISprite _buttonKeyIcon;

		[SerializeField]
		private UISprite _bg;

		[SerializeField]
		private List<UISprite> _stripes;

		[SerializeField]
		private HorizontalLayout _buttonLayout;

		[SerializeField]
		private UIWidget _buttonLabelSpacer;

		[SerializeField]
		private DefaultRenderTextureSetup _tokenBoxRenderSetup;

		private GameObject _tokenMysteryBox;

		private Transform _tokenIcons;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		[UsedImplicitly]
		public void OnPurchaseButtonClicked()
		{
		}

		private void SetupRenderTexture()
		{
		}

		private void SetupTexts()
		{
		}

		private void SetupColors()
		{
		}

		private void RefreshLayout()
		{
		}
	}
}
