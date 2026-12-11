using System;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.FriendsList
{
	public class GameOverCellHelper : MonoBehaviour
	{
		[SerializeField]
		private GameObject _normalFriendContainer;

		[SerializeField]
		private GameObject _addFriendsContainer;

		[SerializeField]
		private UISprite _cellBackground;

		[SerializeField]
		private UITexture _friendPicture;

		[SerializeField]
		private UISprite _rankBackground;

		[SerializeField]
		private UILabel _rankNumber;

		[SerializeField]
		private UILabel _friendName;

		[SerializeField]
		private UILabel _friendScore;

		[SerializeField]
		private UISprite _dummyImage;

		[SerializeField]
		private UISprite _dummyBackground;

		[SerializeField]
		private UILabel _addFriendsLabel;

		private const string DUMMY_SCORE_PLACEHOLDER = "--";

		private bool _isLocalUser;

		private bool _isDummy;

		private Friend _friend;

		private bool _initialized;

		private Action _onAddFriendsClickedAction;

		public void InitLocalUser(int ranking, bool isPlayerRanked = true)
		{
		}

		public void InitFriend(Friend friend, int ranking)
		{
		}

		public void InitDummy(LeaderboardDummyData.LeaderboardDummy dummy)
		{
		}

		public void InitAddFriends(Action onClickAction)
		{
		}

		[UsedImplicitly]
		public void OnAddFriendsClicked()
		{
		}

		private void UpdateCellPicture()
		{
		}

		private void ShowDummyPicture(bool showDummy)
		{
		}

		private void ResetCell()
		{
		}

		private void OnDestroy()
		{
		}

		private void RemoveDelegatesIfNecessary()
		{
		}

		private void OnLocalUserUpdated()
		{
		}

		private void OnFriendUpdatedHandler()
		{
		}
	}
}
