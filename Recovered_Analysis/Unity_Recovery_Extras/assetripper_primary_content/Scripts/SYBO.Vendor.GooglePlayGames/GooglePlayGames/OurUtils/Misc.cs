using UnityEngine;

namespace GooglePlayGames.OurUtils;

public static class Misc
{
	public static T CheckNotNull<T>(T value)
	{
		return default;
	}

	public static bool IsApiException(AndroidJavaObject exception)
	{
		return false;
	}
}
