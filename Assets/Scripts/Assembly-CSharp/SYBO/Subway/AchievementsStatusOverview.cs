using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class AchievementsStatusOverview : TabbedPanel, IRecycleScrollingProvider
	{
		[SerializeField]
		private ConnectSocialProviderWidget _connectToFacebookWidget;

		[SerializeField]
		private Camera _renderCamera;

		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private Transform _content;

		[SerializeField]
		private AchievementWidget _achievementWidgetPrefab;

		[SerializeField]
		private AchievementTrophyWidget _trophyAchievementWidgetPrefab;

		private List<Achievement> _achievements;

		private List<InGameNotificationInstance> _shownWidgetNotifications;

		private List<AchievementWidget> _achievementWidgets;

		private void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		public override void UpdatePanel()
		{
		}

		private void RefreshAchievements(bool refreshExisting = false)
		{
		}

		public override void RefreshPanel()
		{
		}

		private void CollectReward(Achievement achievement)
		{
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}
	}
}
