using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class BundleWithHighlightPromotionWidget : DefaultPromotionShopWidget
	{
		[SerializeField]
		private RewardItemWidget _highlightedItemWidget;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		protected override void BuildProducts()
		{
		}

		public override void CleanupElement()
		{
		}
	}
}
