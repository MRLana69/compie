using System;

namespace SYBO.Core.Settings;

public static class SettingsHelper
{
	public static T MakeDefault<T>() where T : class
	{
		return null;
	}

	public static object MakeDefault(Type type)
	{
		return null;
	}

	public static string MakeID<T>()
	{
		return null;
	}

	public static string MakeID(Type type)
	{
		return null;
	}
}
