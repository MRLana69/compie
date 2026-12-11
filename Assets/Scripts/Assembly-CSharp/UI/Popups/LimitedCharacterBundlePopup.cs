using SYBO.Subway.Promotion;
using UnityEngine;

namespace UI.Popups
{
	public class LimitedCharacterBundlePopup : LimitedCharacterPopup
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
		private Vector3 _kareemPosition;

		[SerializeField]
		private Vector3 _kareemRotation;

		[SerializeField]
		private Vector3 _kareemScale;

		[SerializeField]
		private Vector3 _acePosition;

		[SerializeField]
		private Vector3 _aceRotation;

		[SerializeField]
		private Vector3 _aceScale;

		[SerializeField]
		private Vector3 _boardPositionOffset;

		[Space]
		[SerializeField]
		private UILabel _viewLabel;

		[SerializeField]
		private UISprite _closeButton;

		[SerializeField]
		private string _bundlePopup;

		[SerializeField]
		private UILabel _ribbonLabel;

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
