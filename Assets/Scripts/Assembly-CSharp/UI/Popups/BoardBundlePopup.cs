using InApp;
using InAppPurchase;
using Info;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UI.Popups.BoardBundlePopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class BoardBundlePopup : UIPopup
	{
		[SerializeField]
		private GameObject _topAnchor;

		[SerializeField]
		private UILabel _popupBoardTitle;

		[SerializeField]
		private UILabel _popupBoardName;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		[SerializeField]
		private Layout _timerLayout;

		[SerializeField]
		private UITexture _popupStickerTexture;

		[SerializeField]
		private BoardBundleItem _board;

		[SerializeField]
		private BoardBundleItem _bundle1;

		[SerializeField]
		private BoardBundleItem _bundle2;

		[SerializeField]
		private GameObject _starParticlesPrefab;

		[SerializeField]
		private Transform _starParticleAnchor;

		[SerializeField]
		private UILabel _bestStickerLabel;

		private TimerHelper _timer;

		private BoardBundlePromotion _boardBundlePromotion;

		private HoverboardThemes.ThemeIdentifier _firstCustomSet;

		private HoverboardThemes.ThemeIdentifier _secondCustomSet;

		private Boards.BoardId _boardId;

		private string _boardBundleId;

		private GameObject _particleStars;

		private const string _bundleTier01Id = "com.kiloo.subwayboard.julyboard.bundletier1";

		private const string _bundleTier02Id = "com.kiloo.subwayboard.julyboard.bundletier2";

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void SetupBundle(BoardBundleItem boardBundleItem, Boards.BoardId boardId, InAppItemModel inAppItemModel, PromotionPresentation promotionPresentation)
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

		private void InitializeTimer()
		{
		}

		public void OnCloseClicked()
		{
		}

		[UsedImplicitly]
		public void OnBoardPurchaseClicked()
		{
		}

		[UsedImplicitly]
		public void OnBundle1PurchaseClicked()
		{
		}

		[UsedImplicitly]
		public void OnBundle2PurchaseClicked()
		{
		}

		private void OnPurchaseSuccess(string productid, bool wasrestored, IPurchaseValidationResult validationresult)
		{
		}

		private void OnPurchaseFailedOrCancelled(string id, PurchaseResult result)
		{
		}

		private void SetupTop(Boards.BoardId boardId)
		{
		}
	}
}
