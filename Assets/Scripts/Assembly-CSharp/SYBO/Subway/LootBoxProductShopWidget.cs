using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class LootBoxProductShopWidget : ProductShopWidget
	{
		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		[SerializeField]
		private GameObject[] _fxs;

		private bool _isNotification;

		protected override void RefreshWidget()
		{
		}

		private void UpdateFX()
		{
		}

		public void HandleOnClickInfoButton()
		{
		}

		protected void UpdateInGameNotification()
		{
		}

		private bool IsActiveNotification()
		{
			return false;
		}

		public void ClearNotification()
		{
		}

		public override string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}
	}
}
