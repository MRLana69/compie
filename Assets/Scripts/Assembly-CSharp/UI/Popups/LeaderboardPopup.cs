using System;
using System.Collections.Generic;
using UI.KScrollView;
using UI.Leaderboard;
using UI.Screens;
using UnityEngine;

namespace UI.Popups
{
	public class LeaderboardPopup : UIPopup
	{
		private struct AnalyticsPayload
		{
			public bool facebookLoggedIn { get; set; }
		}

		private class LeaderboardListAdapter : ListAdapter<LeaderboardCell>
		{
			public class AdapterPayload
			{
				public List<LeaderboardCell> contentList;

				public GameObject friendPrefab;

				public GameObject playerPrefab;

				public GameObject spacePrefab;

				public GameObject headerPrefab;

				public Action<Transform> adjustOverlay;
			}

			private readonly AdapterPayload _payload;

			public LeaderboardListAdapter(AdapterPayload payload)
				: base((List<LeaderboardCell>)null)
			{
			}

			public override int GetModelType(int index)
			{
				return 0;
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
			{
				return null;
			}
		}

		[SerializeField]
		private GameObject _friendPrefab;

		[SerializeField]
		private FacebookLoginPromotion _facebookContent;

		[SerializeField]
		private GameObject _spacePrefab;

		[SerializeField]
		private GameObject _headerPrefab;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private ScrollView _scrollView;

		[SerializeField]
		private UIPanel _scrollPanel;

		[SerializeField]
		private UIWidget _overlaySizer;

		[SerializeField]
		private GameObject _lockContent;

		private const int GC_FRIENDS_THRESHOLD = 4;

		private List<LeaderboardCell> _contentList;

		private LeaderboardListAdapter _adapter;

		private bool _facebookLoginRunning;

		private AnalyticsPayload? _socialStateOnShow;

		private const int POSITION_OFFSET_IN_LIST = 2;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void ScrollToMyPosition()
		{
		}

		private int GetMyIndexInTheList()
		{
			return 0;
		}

		protected override void Hide()
		{
		}

		private void LogAnalytics()
		{
		}

		private void UpdateAnchors()
		{
		}

		private void ReloadFriends()
		{
		}

		private void ResetFriendList()
		{
		}

		private void SetListContent()
		{
		}

		private void SetAgeRestrictedContent()
		{
		}

		private void SetOfflineContent()
		{
		}

		private void SetOnlineContent(LeaderboardScreenManager.LeaderboardScreenState screenState)
		{
		}

		private void SetOnlineContentListForLeaderboard(bool fbConnected, Friend[] friends, bool lockList, ref bool facebookButtonActive)
		{
		}

		private void InsertPlayerScoreToLeaderboard(ref int rankCount, ref int nElements, bool isRanked, bool listLocked, bool adjustOverlay)
		{
		}

		private void InsertFriendScoreToLeaderboard(Friend newFriend, ref int rankCount, ref int nElements, bool listLocked)
		{
		}

		private void AddSpaceToList(bool listLocked)
		{
		}

		private void AddGameCenterHeaderToList(bool lockList)
		{
		}

		private void AddFacebookHeaderToList(bool lockList)
		{
		}

		private void SetActiveFacebookLoginButton(bool active)
		{
		}

		private void AddDummiesToList(ref int rankCount, ref int nElements)
		{
		}

		private void AddOverlayAndLockList(bool enable)
		{
		}

		private void AdjustLockOverlay(Transform obj)
		{
		}

		private void FacebookClicked()
		{
		}

		private void FacebookStatusChanged(bool success)
		{
		}

		private void OnFacebookLoginResult(bool loggedIn)
		{
		}

		private void QueueFacebookFailSlideIn(Action onFinishCallback)
		{
		}

		private void OnFailSlideInFinish()
		{
		}
	}
}
