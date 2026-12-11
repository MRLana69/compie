using UnityEngine;

namespace SYBO.Subway
{
	public class MultipleBundlesPromotionShopWidget : BasePromotionShopWidget
	{
		[SerializeField]
		private ProductWidget[] _productWidgets;

		[SerializeField]
		private bool _mustMatchProductCount;

		[SerializeField]
		private int _moreValueBundleIndex;

		protected override bool TryValidatePromotion()
		{
			return false;
		}

		protected override void BuildProducts()
		{
		}

		protected override bool ShouldShowAddedValueLabel()
		{
			return false;
		}

		public override void CleanupElement()
		{
		}
	}
}
