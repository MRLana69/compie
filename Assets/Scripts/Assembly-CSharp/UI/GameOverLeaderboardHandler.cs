using System;
using System.Collections.Generic;
using UI.KScrollView;
using UI.Leaderboard;
using UI.Screens;
using UnityEngine;

namespace UI
{
	public class GameOverLeaderboardHandler : MonoBehaviour
	{
		private class LeaderboardListAdapter : ListAdapter<LeaderboardGameoverCell>
		{
			private readonly GameOverLeaderboardHandler _leaderboardScreen;

			private readonly GameObject _friendPrefab;

			private readonly GameObject _facebookPrefab;

			private readonly GameObject _playerPrefab;

			private readonly GameObject _spacePrefab;

			private const int FRIEND_PREFAB = 0;

			private const int FACEBOOK_PREFAB = 1;

			private const int PLAYER_PREFAB = 2;

			private const int SPACE_PREFAB = 3;

			public LeaderboardListAdapter(List<LeaderboardGameoverCell> contentList, GameObject newFriendPrefab, GameObject newFacebookPrefab, GameObject newPlayerPrefab, GameObject newSpacePrefab, GameOverLeaderboardHandler screenReference)
				: base((List<LeaderboardGameoverCell>)null)
			{
			}

			public void SetNewDataList(List<LeaderboardGameoverCell> leaderboardListT)
			{
			}

			public override int GetModelType(int index)
			{
				return 0;
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass)
			{
				return null;
			}
		}

		public GameObject FriendPrefab;

		public GameObject FacebookLoginPrefab;

		public GameObject SpacePrefab;

		[SerializeField]
		private ScrollView _scrollView;

		[SerializeField]
		private UIPanel _scrollPanel;

		private readonly List<LeaderboardGameoverCell> _contentList;

		private LeaderboardListAdapter _adapter;

		private const int GC_FRIENDS_THRESHOLD = 4;

		private const int POSITION_OFFSET_IN_LIST = 2;

		private bool _facebookLoginRunning;

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		public void ReloadFriends()
		{
		}

		private void ScrollToMyPosition()
		{
		}

		private int GetMyIndexInTheList()
		{
			return 0;
		}

		private void SetListContent()
		{
		}

		private void ResetFriendList()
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

		private void SetOnlineContentListForLeaderboard(bool fbConnected, Friend[] friends, bool lockList)
		{
		}

		private void InsertPlayerScoreToLeaderboard(ref int rankCount, ref int nElements, bool isRanked, bool listLocked)
		{
		}

		private void InsertFriendScoreToLeaderboard(Friend newFriend, ref int rankCount, ref int nElements, bool listLocked)
		{
		}

		private void AddSpaceToList()
		{
		}

		private void InsertFacebookLoginButton(ref int nElements)
		{
		}

		private void AddFacebookButtonToList(ref int nElements, bool noFriends = false, bool lockList = false)
		{
		}

		public void FacebookClicked()
		{
		}

		private void FacebookStatusChanged(bool success)
		{
		}

		public void OnFacebookLoginResult(bool loggedIn)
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
