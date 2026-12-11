using System;
using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class ShopWidget : UIRecycleScrollingElement
	{
		public LayoutCellSize WidgetLayoutCellSize;

		protected Action<ShopWidget> _onUpdateLayout;

		private bool _isPurchaseInProgress;

		protected PurchaseFlowController _purchaseFlowController;

		public int Index { get; private set; }

		public ShopWidgetData ShopWidgetData { get; private set; }

		public ProductData ProductData { get; protected set; }

		protected InGameNotificationsManager InGameNotificationsManager => null;

		public virtual bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		public virtual void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		public virtual string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}

		protected virtual void Awake()
		{
		}

		public virtual void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void HandlePurchaseCompleted(ProductData data)
		{
		}

		public void Refresh()
		{
		}

		protected abstract void RefreshWidget();

		protected virtual ScheduledPromotionData FindValidPromotionData(ShopWidgetData data)
		{
			return null;
		}

		public virtual void HandleOnClickPurchaseButton()
		{
		}

		protected virtual bool InterestedInProduct(ProductData data)
		{
			return false;
		}

		private bool CompareBaseSkinnables(RewardItemData rewardItemData, ProductData data)
		{
			return false;
		}

		protected void TryToPurchase(ProductData productData, RewardOrigin origin = RewardOrigin.Default)
		{
		}
	}
}
