using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

public class PlayGamesPlatform : ISocialPlatform
{
	private static PlayGamesPlatform sInstance;

	private readonly PlayGamesClientConfiguration mConfiguration;

	private PlayGamesLocalUser mLocalUser;

	private IPlayGamesClient mClient;

	private Dictionary<string, string> mIdMap;

	public static PlayGamesPlatform Instance => null;

	public ILocalUser localUser => null;

	private PlayGamesPlatform(PlayGamesClientConfiguration configuration)
	{
	}

	public static void InitializeInstance(PlayGamesClientConfiguration configuration)
	{
	}

	public void Authenticate(Action<bool, string> callback)
	{
	}

	public void Authenticate(Action<bool> callback, bool silent)
	{
	}

	public void Authenticate(Action<bool, string> callback, bool silent)
	{
	}

	public void Authenticate(SignInInteractivity signInInteractivity, Action<SignInStatus> callback)
	{
	}

	public void Authenticate(ILocalUser unused, Action<bool> callback)
	{
	}

	public void Authenticate(ILocalUser unused, Action<bool, string> callback)
	{
	}

	public bool IsAuthenticated()
	{
		return false;
	}

	public void SignOut()
	{
	}

	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
	}

	public string GetUserId()
	{
		return null;
	}

	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}

	public string GetUserDisplayName()
	{
		return null;
	}

	public string GetUserImageUrl()
	{
		return null;
	}

	public void ReportProgress(string achievementID, double progress, Action<bool> callback)
	{
	}

	internal static int progressToSteps(double progress, int totalSteps)
	{
		return 0;
	}

	public void LoadFriends(ILocalUser user, Action<bool> callback)
	{
	}

	private string MapId(string id)
	{
		return null;
	}

	private static Action<T> ToOnGameThread<T>(Action<T> toConvert)
	{
		return null;
	}
}
