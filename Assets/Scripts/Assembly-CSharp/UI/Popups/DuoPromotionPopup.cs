using JetBrains.Annotations;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class DuoPromotionPopup : UIPopup
	{
		private enum EntryPosition
		{
			First = 0,
			Second = 1
		}

		[SerializeField]
		private GameObject _topAnchor;

		[SerializeField]
		private UILabel _popupTitle;

		[SerializeField]
		private UILabel _popupSubTitle;

		[SerializeField]
		private UITexture _popupStickerTexture;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private Transform _timerContainer;

		[SerializeField]
		private Layout _timerLayout;

		[SerializeField]
		private UILabel _labelBanner;

		private TimerHelper _timer;

		[SerializeField]
		private UITexture _character1Texture;

		[SerializeField]
		private UITexture _character2Texture;

		[SerializeField]
		private UITexture _board1Texture;

		[SerializeField]
		private UITexture _board2Texture;

		[SerializeField]
		private UILabel _labelGotoShop;

		[SerializeField]
		private UISprite backgroundSprite;

		[SerializeField]
		private UISprite flashSprite;

		private DuoPromotion _duoPromotion;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private UITexture CharacterTextureForPosition(EntryPosition position)
		{
			return null;
		}

		private void SetupBoards()
		{
		}

		private void SetupCharacters()
		{
		}

		private void SetupCharacter(DuoPromotionEntry entry, EntryPosition position)
		{
		}

		private void SetupBoard(DuoPromotionEntry entry, EntryPosition position)
		{
		}

		private void InitializeTimer()
		{
		}

		private void SetupTop()
		{
		}

		private void SetupBottom()
		{
		}

		[UsedImplicitly]
		public void OnCloseClicked()
		{
		}

		[UsedImplicitly]
		public void OnGoToShop()
		{
		}
	}
}
