using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi;

public class DummyClient : IPlayGamesClient
{
	public void Authenticate(bool silent, Action<SignInStatus> callback)
	{
	}

	public bool IsAuthenticated()
	{
		return false;
	}

	public void SignOut()
	{
	}

	public string GetUserId()
	{
		return null;
	}

	public string GetServerAuthCode()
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

	public void LoadFriends(Action<bool> callback)
	{
	}

	private static void LogUsage()
	{
	}
}
