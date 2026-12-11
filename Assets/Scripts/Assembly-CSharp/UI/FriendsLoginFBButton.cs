using System;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI
{
	public class FriendsLoginFBButton : MonoBehaviour
	{
		[SerializeField]
		private GameObject _connectingContent;

		[SerializeField]
		private GameObject _normalContentLeaderboard;

		[SerializeField]
		private GameObject _overlay;

		[SerializeField]
		private UILabel _leaderboardLabel1;

		[SerializeField]
		private Collider _leaderboardCollider;

		[SerializeField]
		private UISprite _connectingFill;

		[SerializeField]
		private UILabel _connectingLabel;

		[SerializeField]
		private Layout _connectingLayout;

		[SerializeField]
		private Layout _loginLayout;

		private Action _clickedAction;

		private Action _activateReconnect;

		private bool _leaderboardScreen;

		private bool _noFriends;

		private bool _isGameOverScreen;

		public void Init(Action clickedAction, bool leaderboardScreen = false, bool noFriends = false, bool isGameOverScreen = false, Action activateReconnect = null)
		{
		}

		[UsedImplicitly]
		public void ConnectClicked()
		{
		}

		private void SetToLogInState(bool isLeaderboardScreen, bool noFriends, bool isGameOverScreen)
		{
		}

		private void SetToConnectingState()
		{
		}

		private void FBStateChangedHandler()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
