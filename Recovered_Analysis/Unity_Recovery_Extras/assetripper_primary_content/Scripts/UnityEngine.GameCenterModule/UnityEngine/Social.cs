using System;
using UnityEngine.SocialPlatforms;

namespace UnityEngine;

public static class Social
{
	public static ISocialPlatform Active => null;

	public static ILocalUser localUser => null;

	public static void LoadUsers(string[] userIDs, Action<IUserProfile[]> callback)
	{
	}

	public static void ReportProgress(string achievementID, double progress, Action<bool> callback)
	{
	}
}
