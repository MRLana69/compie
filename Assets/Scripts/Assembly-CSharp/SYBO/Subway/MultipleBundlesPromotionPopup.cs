using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class MultipleBundlesPromotionPopup : PromotionPopup
	{
		[SerializeField]
		private ProductWidget[] _productWidgets;

		[SerializeField]
		private bool _mustMatchProductCount;

		[SerializeField]
		private int _moreValueBundleIndex;

		protected override void ApplyStateInfo(ProductPromotionStateInfo stateInfo)
		{
		}

		protected virtual void SetProducts()
		{
		}

		protected override bool ShouldShowAddedValueLabel()
		{
			return false;
		}

		private void HandleTryPurchaseProduct(ProductData productData)
		{
		}

		private void OnPurchaseSucceeded()
		{
		}
	}
}
