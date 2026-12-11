using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class ShopScrollablePanel : StorePanel, IRecycleScrollingProvider
	{
		[SerializeField]
		protected ScrollListSnapping _scrollListSnapping;

		[SerializeField]
		protected Transform _panelRoot;

		[SerializeField]
		protected UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		protected Camera _renderCamera;

		[SerializeField]
		protected Camera _orthoCamera;

		[SerializeField]
		protected ShopLayoutGroupCollection _shopLayoutGroupCollection;

		[SerializeField]
		protected ShopWidgetCollection _shopWidgetCollection;

		[SerializeField]
		protected Transform _modelRoot;

		protected List<GameObject> _shopLayoutGroups;

		protected List<ShopWidgetInfo> _widgetInfo;

		private bool _isPurchaseInProgress;

		protected Action<bool> _onHandleViewportChange;

		private PurchaseFlowController _purchaseFlowController;

		protected virtual void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public abstract ShopLayoutData[] GetLayoutData();

		protected void BuildShopPage()
		{
		}

		private Transform AddShopLayoutGroup(string layoutName)
		{
			return null;
		}

		protected virtual void AddShopWidget(Transform parent, ShopWidgetData widgetData)
		{
		}

		private void HideEmptyLayoutGroups()
		{
		}

		private void SetCorrectSiblingOrder()
		{
		}

		private int FindSnapToPosition()
		{
			return 0;
		}

		private IEnumerator Snap(RectTransform elementTransform)
		{
			return null;
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}

		private void OnWidgetVisibilityUpdate(ShopWidget widget)
		{
		}

		private void OnDataProcessed()
		{
		}

		private void OnIAPRestored(RestoreProductsEventData e)
		{
		}

		protected virtual void HandleOnRefreshShop()
		{
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}
	}
}
