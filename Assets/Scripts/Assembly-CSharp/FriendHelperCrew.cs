using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

public class FriendHelperCrew : MonoBehaviour
{
	[SerializeField]
	private GameObject _collectButton;

	[SerializeField]
	private UILabel _collectButtonLabel;

	[SerializeField]
	private GameObject _progress;

	[SerializeField]
	private UILabel _friendName;

	[SerializeField]
	private UITexture _friendPicture;

	[SerializeField]
	private UISprite _friendBackground;

	[SerializeField]
	private FriendCrewPokeHelper _pokeHelper;

	[SerializeField]
	private Texture2D _dummyImage;

	[SerializeField]
	private Texture2D _dummyFriendImage;

	[SerializeField]
	private UISprite _coinpouchSprite;

	private Friend _friend;

	private CollectCoinsDummy _dummyFriend;

	private const int RUNS_TO_COLLECT = 25;

	private const int REWARD_MIN = 250;

	private const int REWARD_MAX = 350;

	private readonly Color32 CELL_BACKGROUND_COLOR_CLEAR;

	private readonly Color32 CELL_BACKGROUND_COLOR_DARK;

	private readonly Vector3 COLLECT_POSITION;

	private bool _isDummyFriend;

	private bool _hasAddedFriendUpdateHandler;

	[CompilerGenerated]
	private static Action<int> m_OnFriendCoinsReceived;

	public static event Action<int> OnFriendCoinsReceived
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void InitDummyFriend(CollectCoinsDummy dummyFriend, bool backgroundActive = false)
	{
	}

	public void InitFriend(Friend friend, bool backgroundActive = false)
	{
	}

	[UsedImplicitly]
	public void CollectReward()
	{
	}

	private int PayoutAndReturnReward()
	{
		return 0;
	}

	public void Refresh()
	{
	}

	private void OnFriendUpdatedHandler()
	{
	}

	private void OnDestroy()
	{
	}
}
