using System;
using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class SliceManager : MonoBehaviour
	{
		public static Action<Slice> OnSliceViewFullyShown;

		[SerializeField]
		private Transform _sliceRoot;

		[SerializeField]
		private int _renderingDepthStartAt;

		[SerializeField]
		private float _offsetBetweenSlices;

		[SerializeField]
		private ViewBackgroundController _viewBackground;

		[SerializeField]
		private Transform _topBarRoot;

		private int _sliceIdentifier;

		private int _backgroundPosition;

		private int _topBarPosition;

		private List<Slice> _activeSlices;

		private Dictionary<Slice, Transition> _activeTransitions;

		private TopMenuBar _topMenuBar;

		public TopMenuBar TopBar => null;

		private void Awake()
		{
		}

		public void AssignTopBarPrefab(TopMenuBar topMenuBar)
		{
		}

		public void AddAllActiveSlices(List<Slice> list)
		{
		}

		public Slice GetActiveSlice(string sliceName)
		{
			return null;
		}

		public Slice GetSliceAt(int position)
		{
			return null;
		}

		public Slice GetTopMostSlice()
		{
			return null;
		}

		public Slice GetActiveSliceIfContains(string sliceName)
		{
			return null;
		}

		public void ShowSlice(Slice sliceInstance, Transition transition, NavigationContext navigationContext = null, Action onTransitionDone = null)
		{
		}

		public void HideSlice(Slice slice, Transition transition, Action onClosed = null)
		{
		}

		public void UpdateSliceNavigationContext(Slice slice, NavigationContext context)
		{
		}

		public void ViewFullyShown(string sliceName, NavigationContext context)
		{
		}

		public void SendToBack(Slice slice)
		{
		}

		public void SendToFront(Slice slice)
		{
		}

		public void PutBehindOf(Slice slice, Slice otherSlice)
		{
		}

		public void PutInFrontOf(Slice slice, Slice otherSlice)
		{
		}

		public void UpdateSlicesAfterNavigation(List<ViewConfig> visibleViews)
		{
		}

		private void PutInSpot(Slice slice, int spot)
		{
		}

		private void UpdateRendering()
		{
		}

		public Slice GetSlice(Slice slice, int index)
		{
			return null;
		}

		private void DoSliceTransition(Slice slice, Transition transition, Action onDone)
		{
		}

		private void Update()
		{
		}
	}
}
