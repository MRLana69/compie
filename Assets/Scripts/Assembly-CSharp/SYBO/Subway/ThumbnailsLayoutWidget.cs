using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ThumbnailsLayoutWidget : MonoBehaviour
	{
		[Serializable]
		public class MixedLayoutConfig
		{
			public bool StartWithRow;

			public int ChildLayoutCount;

			public LayoutGroup RowPrefab;

			public LayoutGroup ColumnPrefab;

			public LayoutGroup GetRowPrefab(LayoutGroup defaultPrefab)
			{
				return null;
			}

			public LayoutGroup GetColumnPrefab(LayoutGroup defaultPrefab)
			{
				return null;
			}
		}

		[SerializeField]
		private RectTransform _layoutRoot;

		[SerializeField]
		private RewardItemWidget _bundleRewardPrefab;

		[SerializeField]
		private LayoutGroup _columnPrefab;

		[SerializeField]
		private LayoutGroup _rowPrefab;

		[SerializeField]
		private MixedLayoutConfig[] _layoutsPerItemCount;

		[SerializeField]
		private ThumbnailsColorReceiver _thumbnailsColorReceiver;

		private readonly List<RewardItemWidget> _rewardItemWidgets;

		private List<RewardItemData> _items;

		private List<Transform> _itemParents;

		private Camera _renderCamera;

		private Transform _modelRoot;

		public void SetData(List<RewardItemData> items)
		{
		}

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		private void Refresh()
		{
		}

		public void ClearPrevious()
		{
		}

		private void BuildItemsGrid(int itemCount)
		{
		}

		private void BuildLayout(MixedLayoutConfig layoutConfig)
		{
		}

		public void Cleanup()
		{
		}
	}
}
