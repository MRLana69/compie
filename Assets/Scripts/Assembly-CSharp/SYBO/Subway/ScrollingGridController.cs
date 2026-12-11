using System;
using System.Collections;
using SYBO.Common;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ScrollingGridController : MonoBehaviour, IRecycleScrollingProvider
	{
		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private GridLayoutGroup _elementsRoot;

		[SerializeField]
		private UIRecycleScrollingElement _emptyCellPrefab;

		[SerializeField]
		private int _maxCellsPerRow;

		[SerializeField]
		private int _minCellsPerRow;

		[SerializeField]
		private int _minRows;

		[SerializeField]
		private ScrollListSnapping _scrollListSnapping;

		private int _numberOfElements;

		private UIRecycleScrollingElement _contentPrefab;

		private Action<UIRecycleScrollingElement, int> _buildElementCallback;

		public void Setup(int numberOfElements, UIRecycleScrollingElement contentPrefab, Action<UIRecycleScrollingElement, int> buildElementCallback)
		{
		}

		public void CleanupSlots()
		{
		}

		public void RebuildGrid(int newNumberOfElements = -1)
		{
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public void ScrollToSlot(int slotIndex)
		{
		}

		private IEnumerator SnapRoutine(RectTransform elementTransform)
		{
			return null;
		}
	}
}
