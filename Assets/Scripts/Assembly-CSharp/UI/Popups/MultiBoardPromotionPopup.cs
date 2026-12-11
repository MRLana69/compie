using JetBrains.Annotations;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class MultiBoardPromotionPopup : UIPopup
	{
		[SerializeField]
		private UILabel _labelTitle;

		[SerializeField]
		private UILabel _labelSubtitle;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		[SerializeField]
		private Layout _timerLayout;

		[SerializeField]
		private UITexture _imageSticker;

		[SerializeField]
		private UILabel _labelGotoShop;

		[SerializeField]
		private MultiboardPromotionEntryView _leftEntryView;

		[SerializeField]
		private MultiboardPromotionEntryView _centerEntryView;

		[SerializeField]
		private MultiboardPromotionEntryView _rightEntryView;

		private TimerHelper _timer;

		private MultiBoardPromotion _promotion;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void InitEntryViews()
		{
		}

		private void InitTimer()
		{
		}

		private void InitTop()
		{
		}

		private void InitBottom()
		{
		}

		[UsedImplicitly]
		public void OnGoToShop()
		{
		}

		[UsedImplicitly]
		public void OnCloseClicked()
		{
		}
	}
}
