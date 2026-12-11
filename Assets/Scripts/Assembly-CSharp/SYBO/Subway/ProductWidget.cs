using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ProductWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _productName;

		[SerializeField]
		private TextMeshProLocalized _productDescription;

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private ImageLoader _productIconLoader;

		[SerializeField]
		private GameObject _ownedGroup;

		[Space]
		[SerializeField]
		protected SYBOButton _purchaseButton;

		[SerializeField]
		protected AdsButtonWidget _watchAdButton;

		private Action<ProductData> _onTryPurchaseCallback;

		private Action<RewardItemData> _onTryWatchAdSuccessCallback;

		private Action _onTryWatchAdFailureCallback;

		private AdPlacementData _adPlacementData;

		protected ProductData ProductData { get; private set; }

		protected bool IsOwned { get; private set; }

		public virtual void SetData(ProductData product, Action<ProductData> onTryPurchaseCallback = null, Action<RewardItemData> onTryWatchAdSuccessCallback = null, Action onTryWatchAdFailureCallback = null)
		{
		}

		private void InitializeAdData()
		{
		}

		public virtual void Refresh()
		{
		}

		protected virtual void InitializeButtons()
		{
		}

		private void AddButtonListeners()
		{
		}

		private void RemoveButtonListeners()
		{
		}

		public virtual void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public virtual void Cleanup()
		{
		}

		private void HandleWatchAdSuccess()
		{
		}

		private void HandleWatchAdFailure()
		{
		}

		protected virtual void SetProductItemVisuals(ProductData product)
		{
		}

		private string GetIconID(ProductData data)
		{
			return null;
		}

		protected virtual void SetNameAndDescription(ProductData product)
		{
		}

		private void SetText(TextMeshProLocalized textField, string textKey)
		{
		}

		protected virtual void SetPrice(ProductData product)
		{
		}

		private void OnPurchaseButtonPressed()
		{
		}

		private bool IsBuyableWithAds()
		{
			return false;
		}

		private void OnDestroy()
		{
		}
	}
}
