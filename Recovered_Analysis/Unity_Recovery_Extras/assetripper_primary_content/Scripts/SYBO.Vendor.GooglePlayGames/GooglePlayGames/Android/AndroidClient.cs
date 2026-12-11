using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.Android;

public class AndroidClient : IPlayGamesClient
{
	private enum AuthState
	{
		Unauthenticated = 0,
		Authenticated = 1
	}

	private readonly object GameServicesLock;

	private readonly object AuthStateLock;

	private readonly PlayGamesClientConfiguration mConfiguration;

	private ISavedGameClient mSavedGameClient;

	private IEventsClient mEventsClient;

	private IVideoClient mVideoClient;

	private AndroidTokenClient mTokenClient;

	private Player mUser;

	private AuthState mAuthState;

	private IUserProfile[] mFriends;

	private LoadFriendsStatus mLastLoadFriendsStatus;

	private AndroidJavaClass mGamesClass;

	private static string TasksClassName;

	private AndroidJavaObject mFriendsResolutionException;

	private readonly int mLeaderboardMaxResults;

	private readonly int mFriendsMaxResults;

	internal AndroidClient(PlayGamesClientConfiguration configuration)
	{
	}

	public void Authenticate(bool silent, Action<SignInStatus> callback)
	{
	}

	private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback)
	{
		return null;
	}

	private static void InvokeCallbackOnGameThread(Action callback)
	{
	}

	private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data)
	{
	}

	private void InitializeGameServices()
	{
	}

	private void InitializeTokenClient()
	{
	}

	public string GetServerAuthCode()
	{
		return null;
	}

	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}

	public bool IsAuthenticated()
	{
		return false;
	}

	public void LoadFriends(Action<bool> callback)
	{
	}

	private void LoadAllFriends(int pageSize, bool forceReload, bool loadMore, Action<bool> callback)
	{
	}

	private void LoadFriendsPaginated(int pageSize, bool isLoadMore, bool forceReload, Action<LoadFriendsStatus> callback)
	{
	}

	public void SignOut()
	{
	}

	public void SignOut(Action uiCallback)
	{
	}

	public string GetUserId()
	{
		return null;
	}

	public string GetUserDisplayName()
	{
		return null;
	}

	public string GetUserImageUrl()
	{
		return null;
	}

	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
	}

	public void LoadAchievements(Action<Achievement[]> callback)
	{
	}

	public void UnlockAchievement(string achId, Action<bool> callback)
	{
	}

	public void RevealAchievement(string achId, Action<bool> callback)
	{
	}

	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
	{
	}

	private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback)
	{
	}

	private AndroidJavaObject getAchievementsClient()
	{
		return null;
	}

	private AndroidJavaObject getGamesClient()
	{
		return null;
	}

	private AndroidJavaObject getPlayersClient()
	{
		return null;
	}

	private AndroidJavaObject getVideosClient()
	{
		return null;
	}
}
