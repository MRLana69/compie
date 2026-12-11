using System.Collections;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI
{
	public class FacebookLoginButtonOnline : MonoBehaviour
	{
		private enum LoginButtonState
		{
			Simple = 0,
			CouldNotConnectTryAgain = 1,
			Connecting = 2
		}

		[SerializeField]
		private GameObject _simpleContent;

		[SerializeField]
		private UILabel _simpleLabel;

		[SerializeField]
		private Layout _simpleLayout;

		[SerializeField]
		private GameObject _connectingToGameObject;

		[SerializeField]
		private Layout _connectingLayout;

		[SerializeField]
		private UILabel _connectingLabel;

		[SerializeField]
		private GameObject _couldNotConnectTryAgainGameObject;

		[SerializeField]
		private Layout _tryAgainLayout;

		[SerializeField]
		private UILabel _tryAgain1;

		[SerializeField]
		private UILabel _tryAgain2;

		[SerializeField]
		private UIButtonOverlayOff _btnOverlayOffDefault;

		[SerializeField]
		private UIButtonOverlayOff _btnOverlayOffTryAgain;

		private bool _isGameOverScreen;

		private bool _shouldDisplayAwardsSpecific;

		private bool _shouldDisplayTopRunSpecific;

		private LoginButtonState _loginButtonState;

		private bool _enabled;

		public void Init(bool isLoggedIntoFacebook, bool isAwardsSpecific = false, bool isLoggedIntoGC = false, bool isTopRunSpecific = false, bool noGCFriends = false, bool isGameOverScreen = false)
		{
		}

		private void SetState(LoginButtonState newState)
		{
		}

		private void OnDestroy()
		{
		}

		[UsedImplicitly]
		private void OnPress(bool pressed)
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}

		private void FacebookLoggedIn(bool success)
		{
		}

		private IEnumerator UserFeedback()
		{
			return null;
		}

		private void QueueSlideIn(bool success)
		{
		}

		private void FacebookStateChanged()
		{
		}

		private void FriendsConsolidated(bool success)
		{
		}

		private void EnableTouch(bool enable)
		{
		}
	}
}
