using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class NavigationManager : MonoBehaviour
	{
		private struct SliceShowInfo
		{
			public SliceConfig SliceConfig;

			public Slice SliceInstance;

			public bool AlreadyActiveSlice;
		}

		[Serializable]
		private class SliceGoBackInfo
		{
			public Slice Slice;

			public HistoryInfo HistoryInfo;

			public Slice SliceInstance;

			public bool AlreadyActiveSlice;

			public string SliceName => null;

			public SliceGoBackInfo(Slice slice, HistoryInfo historyInfo)
			{
			}
		}

		[Serializable]
		private class HistoryInfo
		{
			public string ViewConfigId;

			public ViewConfig View;

			public NavigationContext Context;

			public HistoryInfo(string viewConfigId, ViewConfig view, NavigationContext context)
			{
			}
		}

		private class OffsetSliceTransitionData
		{
			public Slice Slice;

			public TransitionConfig TransitionConfig;

			public ViewConfig ViewConfig;

			public NavigationContext NavigationContext;

			public float TimeWaited;

			public bool IsReadyForTransitioning => false;

			public OffsetSliceTransitionData(Slice slice, TransitionConfig transitionConfig, ViewConfig view, NavigationContext context = null)
			{
			}
		}

		[SerializeField]
		private SliceManager _sliceManager;

		[SerializeField]
		private InteractionBlocker _interactionBlocker;

		private List<HistoryInfo> _historyStack;

		private List<Slice> _slicesRegisteredForHiding;

		private List<OffsetSliceTransitionData> _showSliceDelayedList;

		private List<OffsetSliceTransitionData> _hideSliceDelayedList;

		private List<NavigationContext> _navigationQueue;

		private ViewConfig _targetView;

		private NavigationContext _targetNavigationContext;

		private int _slicesSuccessful;

		private int _expectedSliceAnimationCount;

		private int _lastNavigationFrame;

		private bool _isReadyForNavigation;

		private bool _didBlockInteractionInLatestNavigation;

		private LibraryViewConfigProvider _viewProvider;

		private HashSet<string> _loadedViews;

		[CompilerGenerated]
		private Action m_OnGoBack;

		[CompilerGenerated]
		private Action<ViewOcclusion> m_OnOcclusionUpdate;

		[CompilerGenerated]
		private Action<NavigationContext> m_OnNavigationStarted;

		[CompilerGenerated]
		private Action<NavigationContext> m_OnNavigationDone;

		private NavigationContext _currentContext;

		public SliceManager SliceManager => null;

		public bool IsReadyForNavigation => false;

		public bool HasCurrentView => false;

		public NavigationContext CurrentViewContext => null;

		public bool HasNavigationQueued => false;

		public ViewConfig CurrentView => null;

		public string CurrentViewId => null;

		public event Action OnGoBack
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<ViewOcclusion> OnOcclusionUpdate
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<NavigationContext> OnNavigationStarted
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<NavigationContext> OnNavigationDone
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Update()
		{
		}

		public List<string> GetLastVisitedViewIds(int n)
		{
			return null;
		}

		public bool IsInHistory(string viewConfigId)
		{
			return false;
		}

		private HistoryInfo PopFromHistory()
		{
			return null;
		}

		public void ClearAll()
		{
		}

		public void ClearNavigationHistory()
		{
		}

		public void ClearQueuedNavigations()
		{
		}

		public void QueueGoBackNavigation()
		{
		}

		public void GoBack()
		{
		}

		public void NavigateDirectlyTo(ViewConfig viewConfig, StateInfo stateInfo = null)
		{
		}

		public void QueueNavigation(string viewConfigId, StateInfo stateInfo = null)
		{
		}

		public void QueueNavigation(NavigationContext navigationContext)
		{
		}

		private void NavigateTo(NavigationContext navigationContext)
		{
		}

		private void OnViewLoaded(ViewConfig viewConfig)
		{
		}

		private void CancelNavigation()
		{
		}

		private void StartNavigation(NavigationContext navigationContext)
		{
		}

		private void ShowLoadError()
		{
		}

		private void NavigateToShowSlice(Slice sliceInstance, TransitionConfig config, NavigationContext navigationContext)
		{
		}

		private void GoBackHideSlice(Slice slice, TransitionConfig config)
		{
		}

		private void SendActiveSlicesInViewToFront(ViewConfig viewConfig, List<SliceGoBackInfo> exceptionList = null)
		{
		}

		private void HandleFinishNavigateTo(NavigationContext context)
		{
		}

		private void HandleFinishGoBack()
		{
		}

		private void UnloadUnusedViews()
		{
		}

		private List<ViewConfig> GetVisibleViews()
		{
			return null;
		}

		public bool IsShowingOrLoadingView(string viewId)
		{
			return false;
		}
	}
}
