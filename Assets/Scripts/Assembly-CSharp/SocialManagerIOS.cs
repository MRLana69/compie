using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kiloo.GameCenter;
using UnityEngine;

public class SocialManagerIOS : MonoBehaviour
{
	public enum GCState
	{
		LoggedOut = 0,
		Authenticating = 1,
		LoadingFriends = 2,
		LoggedIn = 3
	}

	private const string ONLINESETTINGS_FILTER_GC_FRIENDS_KEY = "social_filter_gc_friends";

	private const bool FILTER_GC_FRIENDS_USING_LEADERBOARD_DEFAULT = true;

	private const string GC_LEADERBOARD_ID = "com.kiloo.subwaysurfers.ScoreLeaderboard";

	private static SocialManagerIOS _instance;

	private GCState _gcState;

	private Dictionary<string, GameCenterProfile> _gcFriends;

	private bool _pausePhotoDownloading;

	private int _photoDownloadContext;

	private List<string> _latestPreConsolidationGCIds;

	private List<string> _latestSuccesfullyConsolidationGCIds;

	private static bool _applicationIsQuiting;

	private int _loadFriendsContext;

	private GameCenterPlugin.ShowViewState _lastViewState;

	private string _lastLeaderboardCategory;

	private GameCenterPlugin.LeaderboardTimeScope _lastTimeScope;

	private Action _invalidate;

	[CompilerGenerated]
	private static Action<GameCenterProfile> m_playerPhotoDownloadedHandler;

	public GCState gameCenterState
	{
		get
		{
			return GCState.LoggedOut;
		}
		set
		{
		}
	}

	public bool pausePhotoDownloading
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static SocialManagerIOS instance => null;

	public static bool isInstanced => false;

	private static event Action<GameCenterProfile> playerPhotoDownloadedHandler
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

	private void OnApplicationQuit()
	{
	}

	private static void Init()
	{
	}

	private void Awake()
	{
	}

	public void LoadFriends()
	{
	}

	private IEnumerator RefreshFriendImages(Dictionary<string, GameCenterProfile> gcProfiles)
	{
		return null;
	}

	public IEnumerator DownloadPictureForProfile(GameCenterProfile profile, SocialManager.SocialPictureSize pictureSize, Action<GameCenterProfile, Texture2D> handler)
	{
		return null;
	}

	public void AbortAsynchronousProcesses()
	{
	}

	private void FlurryLogGCFriendsRetrieved(int total, int withGameInstalled)
	{
	}

	private void PerformLoadFriendsDoneActions()
	{
	}

	public bool IsDoneAuthenticating()
	{
		return false;
	}

	public void ReportScore(int newScore)
	{
	}

	public void ShowLeaderBoard()
	{
	}

	public string GetGCListAsStringAndSaveAsPreConsolidated()
	{
		return null;
	}

	public void HandleConsolidatedFriendsSuccess()
	{
	}

	public bool HasUnconsolidatedGCFriends()
	{
		return false;
	}

	public void ClearFriends()
	{
	}

	public bool GCFriendsContainKey(string key)
	{
		return false;
	}

	public GameCenterProfile TryGetUserProfileFromKey(string key)
	{
		return null;
	}

	public void AddInvalidateHandler(Action handler)
	{
	}

	public static void AddPlayerPhotoDownloadedHandler(Action<GameCenterProfile> handler)
	{
	}

	public static void RemovePlayerPhotoDownloadedHandler(Action<GameCenterProfile> handler)
	{
	}

	public static void LogError(string msg, UnityEngine.Object context = null)
	{
	}

	public static void LogWarning(string msg, UnityEngine.Object context = null)
	{
	}

	public static void Log(string msg, UnityEngine.Object context = null)
	{
	}
}
