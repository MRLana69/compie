using System;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyEventTab : TabbedPanel
	{
		[Serializable]
		private class DailyEventPanelMapping
		{
			public string EventId;

			public string AnalyticsName;

			public DailyEventPanel Panel;
		}

		[SerializeField]
		private DailyEventPanelMapping[] _panelMappings;

		[SerializeField]
		private RectTransform _panelRoot;

		[SerializeField]
		private GameObject _noEventsRoot;

		[SerializeField]
		private ViewConfigId _referenceViewConfigId;

		[SerializeField]
		private EventChannelTabNavigation _navigationToTabEvent;

		private DateTime _eventEndTime;

		private string _eventId;

		private DailyEventPanel _eventPanel;

		[SerializeField]
		private Camera _renderCamera;

		[SerializeField]
		private Transform _renderModelsRoot;

		protected override void OnEnable()
		{
		}

		public void SetRenderElements(Camera renderCamera, Transform renderModelsRoot)
		{
		}

		protected override void SetNotification(BreadcrumbNotificationNode ingameNotificationNode)
		{
		}

		private void RefreshNotifications()
		{
		}

		protected override void OnDisable()
		{
		}

		private void ShowPanel(string eventId)
		{
		}

		private void Update()
		{
		}
	}
}
