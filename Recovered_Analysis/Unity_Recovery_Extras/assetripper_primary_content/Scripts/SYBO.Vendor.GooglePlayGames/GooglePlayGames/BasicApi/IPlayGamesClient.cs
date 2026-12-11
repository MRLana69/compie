using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi;

public interface IPlayGamesClient
{
	void Authenticate(bool silent, Action<SignInStatus> callback);

	bool IsAuthenticated();

	void SignOut();

	string GetUserId();

	void LoadFriends(Action<bool> callback);

	string GetUserDisplayName();

	string GetServerAuthCode();

	void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback);

	string GetUserImageUrl();

	void LoadUsers(string[] userIds, Action<IUserProfile[]> callback);

	void LoadAchievements(Action<Achievement[]> callback);

	void UnlockAchievement(string achievementId, Action<bool> successOrFailureCalllback);

	void RevealAchievement(string achievementId, Action<bool> successOrFailureCalllback);

	void SetStepsAtLeast(string achId, int steps, Action<bool> callback);
}
