using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class LeaderboardsPanel : TabbedPanel, IRecycleScrollingProvider
	{
		[SerializeField]
		private bool _updateDataOnEnable;

		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private LeaderboardsScoreWidget _leaderboardsWidget;

		[SerializeField]
		private RectTransform _leaderboardsRoot;

		[SerializeField]
		private ConnectSocialProviderWidget _facebookWidget;

		[SerializeField]
		private ConnectSocialProviderWidget _facebookWidgetNoReward;

		private List<LeaderboardMetaPlayer> _leaderboards;

		private LeaderboardsManager LeaderboardsController => null;

		protected override void OnEnable()
		{
		}

		public void RefreshFacebookWidget()
		{
		}

		private void UpdateLeaderboards()
		{
		}

		public void UpdateWhenEnabled()
		{
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}
	}
}
