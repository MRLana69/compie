using System;

namespace UnityEngine.SocialPlatforms;

public interface ISocialPlatform
{
	ILocalUser localUser { get; }

	void LoadUsers(string[] userIDs, Action<IUserProfile[]> callback);

	void ReportProgress(string achievementID, double progress, Action<bool> callback);

	void Authenticate(ILocalUser user, Action<bool> callback);

	void Authenticate(ILocalUser user, Action<bool, string> callback);

	void LoadFriends(ILocalUser user, Action<bool> callback);
}
