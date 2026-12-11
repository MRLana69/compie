using System;
using System.Collections.Generic;
using SYBO.Components.Pooling;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SingleItemSlotsShopWidget : ShopWidget
	{
		private readonly string _spawnPoolName;

		private const string LayoutGroupRowName = "widget_rowLayoutGroup";

		[SerializeField]
		private GameObject _slotPrefab;

		[SerializeField]
		private ShopLayoutGroupCollection _layoutGroupCollection;

		[SerializeField]
		private bool _useWidgetSpawnPool;

		[SerializeField]
		private Transform _rootTransform;

		private List<PromotionWidgetInfo> _shopWidgetsInfo;

		private SpawnPool _promoWidgetSpawnPool;

		private List<ProductData> _products;

		private string _promotionId;

		private int _numItemsPerRow;

		private Camera _renderCamera;

		private Camera _orthoCamera;

		private Transform _modelRoot;

		private int NumRows => 0;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		private void BuildRow(int nRow)
		{
		}

		private void BuildSlot(ProductData data, Transform parent, int localIndex)
		{
		}

		private GameObject SpawnWidget(GameObject prefab, Transform parent)
		{
			return null;
		}

		public override void CleanupElement()
		{
		}

		private void CleanupContent()
		{
		}

		private void DespawnWidget(GameObject widget)
		{
		}
	}
}
