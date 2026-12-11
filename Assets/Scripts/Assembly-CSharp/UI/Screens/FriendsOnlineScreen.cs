using System;
using System.Collections.Generic;
using UI.KScrollView;
using UnityEngine;

namespace UI.Screens
{
	public class FriendsOnlineScreen : UIScreen
	{
		private class CollectCoinsListAdapter : ListAdapter<CollectCoinsCell>
		{
			private readonly GameObject _friendPrefab;

			private readonly GameObject _recommendPrefab;

			private readonly GameObject _spacePrefab;

			private const int FRIEND_PREFAB = 0;

			private const int FACEBOOK_PREFAB = 1;

			private const int RECOMMEND_PREFAB = 2;

			private const int SPACE_PREFAB = 3;

			public CollectCoinsListAdapter(List<CollectCoinsCell> contentList, GameObject newFriendPrefab, GameObject newRecommendPrefab, GameObject newSpacePrefab)
				: base((List<CollectCoinsCell>)null)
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
		private FacebookLoginPromotion _facebookContentObject;

		[SerializeField]
		private GameObject _recommendPrefab;

		[SerializeField]
		private GameObject _spacePrefab;

		[SerializeField]
		private UILabel _crewHeader;

		private readonly List<CollectCoinsCell> _contentList;

		private CollectCoinsListAdapter _adapter;

		[SerializeField]
		private ScrollView _collectCoinsListView;

		[SerializeField]
		private UIPanel _scrollPanel;

		[SerializeField]
		private GameObject _lockContent;

		private bool _facebookLoginRunning;

		protected override void Init()
		{
		}

		private void HandleSafeArea()
		{
		}

		protected override void Show()
		{
		}

		private void UpdateAnchors()
		{
		}

		protected override void Hide()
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

		private void SetOfflineContent()
		{
		}

		private void SetOnlineContent(CollectCoinsScreenManager.CollectCoinsScreenState screenState)
		{
		}

		private void SetActiveFacebookLoginButton(bool active)
		{
		}

		private void AddDummiesToList(ref int nElements, bool onlyCollectible)
		{
		}

		private void AddOverlayAndLockList(bool enable)
		{
		}

		private void AddSpaceToList()
		{
		}

		private void AddFriendsToList(Friend[] friends, ref int nElement, bool lockList)
		{
		}

		private void AddRecommendButtonToList(ref int nElements)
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
