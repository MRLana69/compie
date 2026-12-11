using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BragCelebrationHandler : MonoBehaviour
{
	public enum State
	{
		NotCalculated = 0,
		BeatenOnlySelf = 1,
		BeatenFriendsOnlyGcOnline = 2,
		BeatenFriendsOnlineAll = 3
	}

	[SerializeField]
	private GameObject _noFriendsStateGo;

	[SerializeField]
	private GameObject _gcFriendsStateGo;

	[SerializeField]
	private GameObject _allFriendsStateGo;

	[SerializeField]
	private GameObject _friendPicture;

	[SerializeField]
	private UILabel _newHighScoreTopTitle;

	[SerializeField]
	private UILabel _highScoreLabel;

	[SerializeField]
	private UILabel _justBeatLabel;

	[SerializeField]
	private UILabel _firstBeatenFriendLabel;

	[SerializeField]
	private UILabel _beatenFriendsLeftLabel;

	[SerializeField]
	private UILabel _bragButtonTitle;

	[SerializeField]
	private UILabel _competeWithFriendsButtonTitle;

	[SerializeField]
	private UITexture _friendPictureTexture;

	[SerializeField]
	private GameObject _bragGo;

	private Friend __bestSurpassedFriend;

	private List<Friend> __surpassedFriends;

	private State _socialState;

	private Friend _bestSurpassedFriend => null;

	private List<Friend> _surpassedFriends => null;

	public State state => State.NotCalculated;

	private void OnValidate()
	{
	}

	private void Awake()
	{
	}

	private void Setup()
	{
	}

	private IEnumerator UpdateUI()
	{
		return null;
	}

	private void CalculateState()
	{
	}

	private void SetStateGameObjectActive(GameObject go)
	{
	}

	private void AnimateUIGameObjectAlpha(GameObject go, float duration, float toAlpha)
	{
	}

	private IEnumerator AnimateWidgetAlpha(UIWidget label, float duration, float toAlpha)
	{
		return null;
	}

	private void OnLargePictureDownloaded(Friend friend, Texture2D picture)
	{
	}

	private void BragBtnClicked()
	{
	}

	private void LoginToFacebookBtnClicked()
	{
	}
}
