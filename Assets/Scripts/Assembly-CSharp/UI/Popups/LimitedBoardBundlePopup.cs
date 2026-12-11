using SYBO.Subway.Promotion;
using UnityEngine;

namespace UI.Popups
{
	public class LimitedBoardBundlePopup : LimitedBoardPopup
	{
		[SerializeField]
		private int _buyButtonWidth;

		[SerializeField]
		private int _buyButtonHeight;

		[SerializeField]
		private Vector3 _buttonOffset;

		[SerializeField]
		private UITexture _renderTexture;

		[SerializeField]
		private Vector3 _characterPositionOffset;

		[SerializeField]
		private Vector3 _rotationOffset;

		[SerializeField]
		private Vector3 _boardPositionOffset;

		[SerializeField]
		[Space]
		private UILabel _viewLabel;

		[SerializeField]
		private UISprite _closeButton;

		[SerializeField]
		private string _bundlePopup;

		[SerializeField]
		private UILabel _ribbonLabel;

		private CharacterBoardBundleRenderTextureSetup _textureSetup;

		private DuoPromotion _promotion;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		public void OnViewBundleClicked()
		{
		}

		private void SetupModel(DuoPromotionEntry[] payload)
		{
		}
	}
}
