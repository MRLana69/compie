using System;
using UnityEngine;

namespace Unity.Notifications.Android;

internal static class AndroidNotificationExtensions
{
	public static GroupAlertBehaviours ToGroupAlertBehaviours(this int groupAlertBehaviour)
	{
		return GroupAlertBehaviours.GroupAlertAll;
	}

	public static Color ToColor(this int color)
	{
		return default;
	}

	public static int ToInt(this Color? color)
	{
		return 0;
	}

	public static long ToLong(this DateTime dateTime)
	{
		return 0L;
	}

	public static DateTime ToDatetime(this long dateTime)
	{
		return default;
	}

	public static long ToLong(this TimeSpan? timeSpan)
	{
		return 0L;
	}

	public static TimeSpan ToTimeSpan(this long timeSpan)
	{
		return default;
	}
}
