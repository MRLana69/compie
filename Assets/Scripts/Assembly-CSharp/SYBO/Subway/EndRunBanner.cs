using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class EndRunBanner : MonoBehaviour
	{
		public const string EndRunAdPlacementID = "dailyVideo_endRun";

		[SerializeField]
		private GameObject _adsBanner;

		[SerializeField]
		private GameObject _coinDoublerBanner;

		[SerializeField]
		private GameObject _gotoShopBanner;

		[SerializeField]
		private DailyVideoAdWatchingControl _dailyVideoControl;

		[SerializeField]
		private Transform _promotionBannerRoot;

		[SerializeField]
		private PriceDisplay _buyDoubleCoinsPriceDisplay;

		[SerializeField]
		private SYBOButton _coinDoublerButton;

		[SerializeField]
		private EndRunPromotionBannerMapping[] _endRunPromotionBannerCollection;

		private PurchaseFlowController _purchaseFlowController;

		private ProductData _doubleCoinsProduct;

		private int _dailyVideoEndRunCap;

		private EndRunSingleProductPromoWidget _currentPromoWidget;

		public void Initialize(bool doRefresh = true)
		{
		}

		public void Refresh()
		{
		}

		private void HideAllVisuals()
		{
		}

		public void Dismiss()
		{
		}

		private void RemoveListeners()
		{
		}

		public void RefreshPromotion(ScheduledPromotionData data)
		{
		}

		private void ClearPromotion()
		{
		}

		private void SelectPromoWidget(PromotionData data)
		{
		}

		private GameObject TryGetPromotionWidget(PromotionEndRunBannerWidgetType type)
		{
			return null;
		}

		private void IncreaseAdVisualizations()
		{
		}

		private bool DailyVideoAvailable()
		{
			return false;
		}

		private bool ShouldShowAds()
		{
			return false;
		}

		public void RefreshAds()
		{
		}

		public void RefreshCoinDoubler()
		{
		}

		public void ForceVisualFallback()
		{
		}

		private void HandleAdWatchedSuccess(RewardItemData reward)
		{
		}

		private void HandleCoinDoublerClicked()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
