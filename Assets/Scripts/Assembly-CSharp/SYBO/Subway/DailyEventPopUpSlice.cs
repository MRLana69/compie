using System;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyEventPopUpSlice : Slice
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
		private Camera _renderCamera;

		[SerializeField]
		private Transform _renderModelsRoot;

		[SerializeField]
		private EventChannelTabNavigation _navigationToTabEvent;

		private DateTime _eventEndTime;

		private string _eventId;

		private DailyEventPanel _eventPanel;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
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
