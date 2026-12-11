using UnityEngine;

namespace SYBO.Subway
{
	public class BundleWithHighlightPopup : SingleProductPromotionPopup
	{
		[SerializeField]
		private RewardItemWidget _highlightedItemWidget;

		[SerializeField]
		private Transform _3dModelRoot;

		[SerializeField]
		private Camera _3dRenderCamera;

		protected override void SetProducts()
		{
		}
	}
}
