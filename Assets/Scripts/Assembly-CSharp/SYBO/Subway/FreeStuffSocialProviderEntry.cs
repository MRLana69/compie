using System;
using SYBO.Auth.Meta;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class FreeStuffSocialProviderEntry : ShopWidget
	{
		[SerializeField]
		private SYBOButton _rewardButton;

		[SerializeField]
		private GameObject _getRewardWidgets;

		[SerializeField]
		private GameObject _connectWidgets;

		[SerializeField]
		private ImageLoader _imageLoader;

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		private void UpdateVisuals(AuthProvider auth)
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		private void CollectWeeklyReward()
		{
		}

		protected override void HandlePurchaseCompleted(ProductData data)
		{
		}

		public override string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}

		protected override void OnDestroy()
		{
		}
	}
}
