using System;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.Analytics
{
	public class AnalyticsNavigationController : MonoBehaviour
	{
		[Serializable]
		public class TabNavigation
		{
			public ViewConfigId ViewConfigId;

			public string Name;

			public bool Equals(TabNavigation other)
			{
				return false;
			}
		}

		[SerializeField]
		private EventChannelTabNavigation _navigationToTabEvent;

		[SerializeField]
		private List<ViewConfigId> _trackedViewsId;

		private List<string> _trackedViewsIdValues;

		[SerializeField]
		private List<TabNavigation> _trackedTabNavigations;

		private ScreenShownEvent _screenShownEvent;

		[SerializeField]
		private bool _debug;

		private string _previousViewId;

		private string _currentViewId;

		private string _previousTabName;

		private string _currentTabName;

		private bool _timerActive;

		private float _timeInCurrentView;

		private bool ShouldReportEvent => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void HandleNavigatedToView(NavigationContext context)
		{
		}

		private void HandleNavigationToTab(TabNavigation tabNavigation)
		{
		}

		private bool IsTabNavigationTracked(TabNavigation tabNavigation)
		{
			return false;
		}

		private void TrackView(NavigationContext context, string tabName)
		{
		}

		private string GetViewName(string viewConfigId, string tabName)
		{
			return null;
		}

		private string GetNextViewData(NavigationContext context)
		{
			return null;
		}
	}
}
