using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class NotEnoughOtherCurrencySlice : Slice
	{
		private const string NeedHeadStartTitle = "needHeadstartsTitle";

		private const string NeedHeadStartDescription = "needHeadstartsDescription";

		private const string HeadstartProductId = "headstart_single";

		private const string NeedScoreBoosterTitle = "needScoreBoostersTitle";

		private const string NeedScoreBoosterDescription = "needScoreBoostersDescription";

		private const string ScoreboosterProductId = "scoreBooster_single";

		private const string NeedHoverboardTitle = "needHoverboardsTitle";

		private const string NeedHoverboardDescription = "needHoverboardsDescription";

		private const string HoverboardProductId = "hoverboard_single";

		private const string FreePurchaseKey = "ui.store.free";

		private const string TokenBoxProductId = "token_box";

		private const string YouHave = "youHave";

		[SerializeField]
		private TextMeshProUGUI _titleText;

		[SerializeField]
		private TextMeshProUGUI _youHaveText;

		[SerializeField]
		private TextMeshProUGUI _footerText;

		[SerializeField]
		private PriceDisplay _tokenBoxPriceDisplay;

		[SerializeField]
		private PriceDisplay _currencyPriceDisplay;

		[SerializeField]
		private TextMeshProUGUI _adWatchButtonText;

		[SerializeField]
		private SYBOButton _purchaseTokenBoxButton;

		[SerializeField]
		private SYBOButton _purchaseButton;

		[SerializeField]
		private AdsButtonWidget _adWatchWidget;

		[SerializeField]
		private GameObject _regularWidget;

		[SerializeField]
		private GameObject _tokenBoxWidget;

		[SerializeField]
		private GameObject _hoverboardModel;

		[SerializeField]
		private GameObject _scoreBoosterModel;

		[SerializeField]
		private GameObject _headStartModel;

		private NotEnoughCurrencyStateInfo _stateInfo;

		private ProductData _buyableProduct;

		private RewardItemData _reward;

		private CurrencyType _freeCurrencyWithAds;

		private PurchaseFlowController _purchaseFlowController;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private bool _boughtCurrency;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void HeadStartSetup()
		{
		}

		private void ScoreBoosterSetup()
		{
		}

		private void HoverboardSetup()
		{
		}

		private void SetupAdWidget(AdPlacementOptionsId id)
		{
		}

		private void HandleTryPurchaseProduct()
		{
		}

		private void HandleTryPurchaseTokenBox()
		{
		}

		private void OnProductPurchaseSucceeded()
		{
		}

		private void OnTokenPurchaseSucceeded()
		{
		}

		private void OnPurchaseFailed()
		{
		}

		private void HandleCollectFreeTokenBox()
		{
		}

		public void OnRewardedAdSuccessful()
		{
		}

		public override void Hide()
		{
		}

		public void Close()
		{
		}
	}
}
