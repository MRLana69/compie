using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ThreeSeparateItemsShopWidget : ProductShopWidget
	{
		[SerializeField]
		private GameObject _productsRoot;

		[SerializeField]
		private BaseRewardWidget[] _rewardItemWidgets;

		[SerializeField]
		private Image _promotedImage;

		[SerializeField]
		private ImageLoader _promotedImageLoader;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private GameObject _badgeRoot;

		[SerializeField]
		private TMP_Text _badgeText;

		private string _currentPromotionSprite;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		protected override void BuildPromotion()
		{
		}

		private void RefreshBadge()
		{
		}

		public override void CleanupElement()
		{
		}
	}
}
