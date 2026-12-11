using System;
using System.Collections.Generic;
using SYBO.Components.Pooling;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SmartPromotionGroupWidget : ShopWidget
	{
		private const string LayoutGroupRowName = "widget_rowLayoutGroup";

		private const string LayoutGroupGridName = "widget_gridLayoutGroup";

		private readonly string _spawnPoolName;

		[SerializeField]
		private ShopLayoutGroupCollection _shopLayoutGroupCollection;

		[SerializeField]
		private ShopWidgetCollection _shopWidgetCollection;

		[Space]
		[SerializeField]
		private Transform _contentRoot;

		[SerializeField]
		private bool _useWidgetSpawnPool;

		private List<ScheduledPromotionData> _groupPromotions;

		private List<PromotionWidgetInfo> _shopWidgets1x1;

		private List<PromotionWidgetInfo> _shopWidgets3x1;

		private List<GameObject> _usedLayoutGroups;

		private List<PromotionWidgetInfo> _widgetsInfo;

		private string _groupId;

		private int _globalIndex;

		private SpawnPool _promoWidgetSpawnPool;

		private Camera _renderCamera;

		private Camera _orthoCamera;

		private Transform _modelRoot;

		private bool IsEmpty => false;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		private void BuildGroup()
		{
		}

		private void TryAddWidgetToList(List<PromotionWidgetInfo> list, PromotionWidgetInfo widgetInfo, LayoutCellSize Size)
		{
		}

		private void BuildElementsGroup1x3()
		{
		}

		private void BuildElementsGroup1x1()
		{
		}

		private Transform AddShopLayoutGroup(string layoutName)
		{
			return null;
		}

		private void AddWidget(Transform parent, PromotionWidgetInfo widgetInfo)
		{
		}

		private GameObject SpawnWidget(GameObject prefab, Transform parent)
		{
			return null;
		}

		private void DespawnWidget(GameObject widget)
		{
		}

		protected override void HandlePurchaseCompleted(ProductData data)
		{
		}

		private bool UpdateGroupContent()
		{
			return false;
		}

		protected override bool InterestedInProduct(ProductData data)
		{
			return false;
		}

		private void CleanupContent()
		{
		}

		private void CleanupWidgets()
		{
		}

		private void ClearLists()
		{
		}

		public override void CleanupElement()
		{
		}
	}
}
