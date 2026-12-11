using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BundleWidget : ProductWidget
	{
		public enum InfoButtonDisplayMode
		{
			AlwaysShow = 0,
			ShowIfContainsNonConsumable = 1
		}

		[SerializeField]
		private bool _onlyShowConsumables;

		[SerializeField]
		private ThumbnailsElasticRowWidget _thumbnailsElasticRowWidget;

		[SerializeField]
		private InfoButtonDisplayMode _infoButtonDisplayMode;

		[SerializeField]
		private PromotionInfoWidget _infoWidget;

		[SerializeField]
		private SYBOButton _infoButton;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		protected override void SetProductItemVisuals(ProductData product)
		{
		}

		private void SetInfoButtonVisuals(ProductData product)
		{
		}

		public override void Cleanup()
		{
		}

		private void HandleInfoButtonClicked()
		{
		}
	}
}
