using System;
using System.Threading.Tasks;
using DG.Tweening;
using SYBO.Common;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ScrollingSelector : MonoBehaviour, IRecycleScrollingProvider
	{
		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private RectTransform _elementsRoot;

		[SerializeField]
		private ScrollingSelectorElement _entryPrefab;

		[SerializeField]
		private RectTransform _selectedElementFrame;

		[SerializeField]
		private float _snapVelocityThreshold;

		[SerializeField]
		private float _snapTime;

		[SerializeField]
		private UnityEventInt _selectedIndexChanged;

		[SerializeField]
		private UnityEventInt _selectedIndexChangedByUser;

		private Action<UIRecycleScrollingElement, int> _buildElementCallback;

		private int _numberOfElements;

		private const int DelayForScrollSetupMS = 200;

		private bool _isDirty;

		private bool _isDragging;

		private bool _isSnapping;

		private Tweener _snapTween;

		private float _elementHeight;

		private int _selectedElementIndex;

		private bool _setupCompleted;

		public ScrollRect ScrollRect => null;

		public int SelectedElementIndex
		{
			get
			{
				return 0;
			}
			protected set
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public Task Setup(int numberOfElements, Action<UIRecycleScrollingElement, int> buildElementCallback, int firstSelectedIndex = 0)
		{
			return null;
		}

		private Task InitializationRoutine(int firstSelected)
		{
			return null;
		}

		private void LateUpdate()
		{
		}

		private void UpdateSelectedElement()
		{
		}

		private float GetElementNormalizedPos(int elementIndex)
		{
			return 0f;
		}

		private void HandleOnScrollRectScroll(Vector2 arg0)
		{
		}

		private void RefreshElementAnimations()
		{
		}

		public void OnBeginDrag()
		{
		}

		public void OnEndDrag()
		{
		}

		public void SnapToElementImmediate(int index)
		{
		}

		public void SnapToElement(int index)
		{
		}

		public void SelectPrevious()
		{
		}

		public void SelectNext()
		{
		}

		private void KillCurrentSnap()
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
	}
}
