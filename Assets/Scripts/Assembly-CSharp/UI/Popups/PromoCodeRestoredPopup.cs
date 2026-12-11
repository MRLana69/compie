using System.Collections.Generic;
using JetBrains.Annotations;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class PromoCodeRestoredPopup : UIPopup
	{
		private enum RestoredType
		{
			Character = 0,
			Board = 1,
			Coins = 2,
			Keys = 3
		}

		[SerializeField]
		private GameObject _restoredContentPrefab;

		[SerializeField]
		private GameObject _payloadContentObj;

		[SerializeField]
		private UILabel _headerLabel;

		[SerializeField]
		private UILabel _okButtonLabel;

		[SerializeField]
		private UISprite _blueBGSprite;

		[SerializeField]
		private UISprite[] _raySprites;

		[SerializeField]
		private ButtonColor _buttonColor;

		[SerializeField]
		private UISprite _buttonFillSprite;

		[SerializeField]
		private UISprite _buttonGlintSprite;

		[SerializeField]
		private Layout _contentLayout;

		private List<GameObject> _restoredContents;

		private const string CHARACTER_ICON = "ic_character";

		private const string KEY_ICON = "ic_keys";

		private const string COIN_ICON = "ic_coins";

		private const string BOARD_ICON = "ic_boards";

		private const float RAY_COLOR_ALPHA = 0.2f;

		private const float RESTORED_CONTENT_LOGO_SIZE = 21f;

		private float _restoredContentsMaxWidth;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void BasicSetup()
		{
		}

		protected override void Show()
		{
		}

		private void ClearContent()
		{
		}

		private void AddRestoredContentToList(RestoredType type)
		{
		}

		[UsedImplicitly]
		public void ClosePopupClicked()
		{
		}
	}
}
