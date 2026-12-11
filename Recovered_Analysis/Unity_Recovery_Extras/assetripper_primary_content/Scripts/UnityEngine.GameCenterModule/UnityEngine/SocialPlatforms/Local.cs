using System;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms.Impl;

namespace UnityEngine.SocialPlatforms;

public class Local : ISocialPlatform
{
	private static LocalUser m_LocalUser;

	private List<UserProfile> m_Friends;

	private List<UserProfile> m_Users;

	private List<AchievementDescription> m_AchievementDescriptions;

	private List<Achievement> m_Achievements;

	private List<Leaderboard> m_Leaderboards;

	private Texture2D m_DefaultTexture;

	public ILocalUser localUser => null;

	void ISocialPlatform.Authenticate(ILocalUser user, Action<bool> callback)
	{
	}

	void ISocialPlatform.Authenticate(ILocalUser user, Action<bool, string> callback)
	{
	}

	void ISocialPlatform.LoadFriends(ILocalUser user, Action<bool> callback)
	{
	}

	public void LoadUsers(string[] userIDs, Action<IUserProfile[]> callback)
	{
	}

	public void ReportProgress(string id, double progress, Action<bool> callback)
	{
	}

	private bool VerifyUser()
	{
		return false;
	}

	private void PopulateStaticData()
	{
	}

	private Texture2D CreateDummyTexture(int width, int height)
	{
		return null;
	}
}
