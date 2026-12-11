using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class NotEnoughCoinsOrKeysSlice : Slice
	{
		private const string NeededTextId = "needed";

		private const int WidgetCount = 3;

		[SerializeField]
		private GameObject _coinsHeaderIcon;

		[SerializeField]
		private GameObject _keysHeaderIcon;

		[SerializeField]
		private GameObject _boombotWidget;

		[SerializeField]
		private RewardedAdWatchingControl _freeCoinsAdWathingControlPrefab;

		[SerializeField]
		private RewardedAdWatchingControl _freeKeysAdWathingControlPrefab;

		[SerializeField]
		private TextMeshProUGUI _currencyTypeText;

		[SerializeField]
		private TextMeshProUGUI _currencyNeededText;

		[SerializeField]
		private ShopWidgetCollection _shopWidgetCollection;

		[SerializeField]
		private Transform _layoutRoot;

		private List<ShopWidgetData> _widgets;

		private NotEnoughCurrencyStateInfo _stateInfo;

		private RewardedAdWatchingControl _freeCoinsAdWathingControl;

		private RewardedAdWatchingControl _freeKeysAdWathingControl;

		public override void PrepareShow()
		{
		}

		private void SetValidWidgets(ShopWidgetData[] shopWidgetData)
		{
		}

		private void ShowRelevantWidgets()
		{
		}

		private void OnWatchedDailyKeyVideo()
		{
		}

		private void AddShopWidget(int index, ShopWidgetData widgetData)
		{
		}

		private void OnPurchaseSucceeded(ProductData data)
		{
		}

		public void CloseButtonClicked()
		{
		}

		private void HandleVideoAdWatchedSuccess(RewardItemData reward)
		{
		}

		private void UpdateCurrencyNeeded()
		{
		}

		private void UpdateAmountMissing(int amount)
		{
		}

		public override void PrepareHide()
		{
		}
	}
}
