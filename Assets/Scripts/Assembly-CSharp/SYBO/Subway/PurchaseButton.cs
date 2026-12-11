using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class PurchaseButton : MonoBehaviour
	{
		public enum PurchaseButtonResult
		{
			Default = 0,
			Failure = 1,
			SuccessByAd = 2,
			RequestedByCurrency = 3
		}

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		protected SYBOButton _purchaseByCurrencyButton;

		[SerializeField]
		protected AdsButtonWidget _purchaseByAdButton;

		private AdPlacementData _adPlacementData;

		private Action<PurchaseButtonResult> _callback;

		private Currency _price;

		public void SetData(Currency price, Action<PurchaseButtonResult> callback)
		{
		}

		private void InitializeAdData(string placement)
		{
		}

		protected virtual void InitializeButtons()
		{
		}

		protected virtual void SetPrice(Currency price)
		{
		}

		private void AddButtonListeners()
		{
		}

		private void RemoveButtonListeners()
		{
		}

		private void HandleWatchAdFailure()
		{
		}

		private void HandleWatchAdSuccess()
		{
		}

		private void OnPurchaseButtonPressed()
		{
		}

		private bool IsBuyableWithAds()
		{
			return false;
		}
	}
}
