using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.KScrollView
{
	public class ScrollView : MonoBehaviour
	{
		private enum Infinite
		{
			None = 0,
			BothWays = 1
		}

		private enum BoundsCalculationMode
		{
			FullSize = 0,
			Incremental = 1
		}

		private enum Arrangement
		{
			Vertical = 0,
			Horizontal = 1
		}

		private class Recycler
		{
			public readonly List<Container> activeContainers;

			private readonly Dictionary<int, List<Container>> _recycledContainers;

			public void AddToBeginningOfActiveContainers(Container container)
			{
			}

			public void AddToEndOfActiveContainers(Container container)
			{
			}

			public Container FirstContainer()
			{
				return null;
			}

			public Container LastContainer()
			{
				return null;
			}

			public bool HasActiveContainers()
			{
				return false;
			}

			public void RecycleContainer(Container container)
			{
			}

			public void Clear()
			{
			}

			public Container RequestContainer(int modelType)
			{
				return null;
			}

			public void RecycleActiveContainers()
			{
			}

			public void SetActiveContainerPositions()
			{
			}

			public string PrintActiveContainers()
			{
				return null;
			}
		}

		[SerializeField]
		private Arrangement _arrangement;

		[SerializeField]
		private int _cellPaddingHorizontal;

		[SerializeField]
		private int _cellPaddingVertical;

		[SerializeField]
		private Infinite _infinite;

		private UICenterOnChild _centerOnChild;

		[NonSerialized]
		private UIPanel _rootPanel;

		[NonSerialized]
		private UIScrollView _uiScrollView;

		private Vector2 _nextAppendPosition;

		private Vector2 _nextPrependPosition;

		private bool _dataChangedDelegatesAdded;

		private AbstractListAdapter _adapter;

		private Recycler _recycler;

		private int _firstContainerDataIndex;

		private int _lastContainerDataIndex;

		private SpringPanel _springPanel;

		public Action onPreLayout;

		private int _currentMaxListCount;

		private int _currentMinListCount;

		[SerializeField]
		private BoundsCalculationMode _boundsCalculationMode;

		private Bounds _listViewBounds;

		public UIPanel rootPanel => null;

		public UIScrollView uiScrollView => null;

		public Bounds listViewBounds => default;

		public bool infinite => false;

		private int GetDataEntryCount()
		{
			return 0;
		}

		private int GetLastDataEntryIndex()
		{
			return 0;
		}

		private void InitScrollView()
		{
		}

		[UsedImplicitly]
		private void Start()
		{
		}

		private void OnClipMove(UIPanel panel)
		{
		}

		private void ClearList()
		{
		}

		private void OnDataSetChanged(int selection)
		{
		}

		public void CancelLoading()
		{
		}

		public void SetAdapter(AbstractListAdapter adapter)
		{
		}

		public void PrintActiveContainers()
		{
		}

		private void PrependContainer(int position, Container container, bool setPosition)
		{
		}

		private void AppendContainer(int position, Container container, bool setPosition)
		{
		}

		public void SetSelection(int positionIndex, ContainerPivot containerPivot = ContainerPivot.Top, float offset = 0f)
		{
		}

		public void SmoothScrollToIndex(int dataIndex, ContainerPivot containerPivot = ContainerPivot.Center, Action onFinished = null)
		{
		}

		public void SmoothScrollToItem(Transform target, ContainerPivot containerPivot = ContainerPivot.Center, Action onFinished = null)
		{
		}

		private void SmoothScrollToOffset(Vector3 localOffset, Action onFinished, float strength = 8f)
		{
		}

		public IEnumerator AnimateSwapPositions(int dataPosition1, int dataPosition2, float time, Action onComplete = null)
		{
			return null;
		}

		public void Recenter()
		{
		}

		private void FillFromIndex(int i, float topOffset, ContainerPivot containerPivot = ContainerPivot.None)
		{
		}

		private bool ShouldRecycleContainer(Container container)
		{
			return false;
		}

		private bool ShouldAppendContainer(Container container)
		{
			return false;
		}

		private bool ShouldPrependContainer(Container container)
		{
			return false;
		}

		private void RecycleContainersAtBeginning()
		{
		}

		private void HandleScrollUp()
		{
		}

		private void AppendContainerToBounds(Container container)
		{
		}

		private void RecycleContainersAtEnd()
		{
		}

		private void HandleScrollDown()
		{
		}

		private void PrependContainerToBounds(Container container)
		{
		}

		private void CalculateVirtualRelativeWidgetBounds(BoundsCalculationMode mode)
		{
		}

		[CanBeNull]
		public Container GetFirstVisibleContainerOnScreen()
		{
			return null;
		}

		private static void Log(string msg)
		{
		}
	}
}
