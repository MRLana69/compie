using System;
using System.Collections;
using System.Collections.Generic;
using UI.FriendsList;
using UI.KScrollView;
using UI.Screens;
using UnityEngine;

namespace UI
{
	public class GameOverFriendsListHandler : MonoBehaviour
	{
		private class FriendsListAdapter : ListAdapter<GameOverFriendsListCell>
		{
			private readonly GameObject _friendPrefab;

			private GameOverFriendsListHandler _listHandler;

			private const int FRIEND_PREFAB = 0;

			public FriendsListAdapter(List<GameOverFriendsListCell> contentList, GameObject newFriendPrefab, GameOverFriendsListHandler listHandler)
				: base((List<GameOverFriendsListCell>)null)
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

		[SerializeField]
		private GameObject _cellPrefab;

		[SerializeField]
		private ScrollView _scrollView;

		[SerializeField]
		private UIPanel _scrollViewPanel;

		[SerializeField]
		private AnimationCurve _scrollViewAnimationCurve;

		[SerializeField]
		private float _scrollViewAnimationTime;

		[SerializeField]
		private float _scrollViewAnimationStartDelay;

		private const int POSITION_OFFSET_IN_LIST = 2;

		private const int VISIBLE_ITEMS_IN_LIST = 6;

		private bool _initialized;

		private readonly List<GameOverFriendsListCell> _contentList;

		private FriendsListAdapter _adapter;

		private bool _facebookLoginRunning;

		private bool _hasPeekedList;

		private void Init()
		{
		}

		public void Reset()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void ReloadFriends()
		{
		}

		private void SetInitialListSelection()
		{
		}

		private void ScrollToMyPosition()
		{
		}

		private IEnumerator PeekListAnimation(float distance, float duration, Action onComplete)
		{
			return null;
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

		private void SetPlayerAndDummies(bool isAgeRestricted = false)
		{
		}

		private void SetOnlineContent(LeaderboardScreenManager.LeaderboardScreenState screenState)
		{
		}

		private void SetOnlineContentListForLeaderboard(Friend[] friends, bool isFbLogged)
		{
		}

		private void InsertPlayerScoreToLeaderboard(ref int rankCount, ref int nElements, bool isRanked)
		{
		}

		private void InsertFriendScoreToLeaderboard(Friend newFriend, ref int rankCount, ref int nElements)
		{
		}

		private void InsertAddFriendsToLeaderboard(ref int nElements)
		{
		}

		private void InsertDummiesToLeaderboard(List<LeaderboardDummyData.LeaderboardDummy> dummies, ref int nElements)
		{
		}

		private void FacebookClicked()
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
