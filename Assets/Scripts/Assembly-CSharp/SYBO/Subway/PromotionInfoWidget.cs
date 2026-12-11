using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class PromotionInfoWidget : MonoBehaviour
	{
		[SerializeField]
		private PromotionInfoItem _productInfoItemPrefab;

		[SerializeField]
		private RectTransform _positionRoot;

		[SerializeField]
		private GameObject _canvasRootObject;

		private List<PromotionInfoItem> _instantiatedRows;

		[SerializeField]
		private UIElementSpawner _spawner;

		private List<RewardItemData> _lastDisplayedProducts;

		public void SetData(List<RewardItemData> productItemDatas, Transform referenceTransform = null)
		{
		}

		private void ApplyPromotionData(List<RewardItemData> productItemDatas)
		{
		}

		public void Cleanup()
		{
		}

		public void Close()
		{
		}
	}
}
