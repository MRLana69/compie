using System;
using UnityEngine;

public static class Utils
{
	private enum LocaleComponents
	{
		language = 0,
		countryCode = 1
	}

	private static int randomNumber;

	public static string stackTrace => null;

	public static StringComparison stringComparison => StringComparison.CurrentCulture;

	public static StringComparison stringComparisonIgnoreCase => StringComparison.CurrentCulture;

	public static StringComparer stringComparer => null;

	public static StringComparer stringComparerIgnoreCase => null;

	public static T FindObject<T>(this MonoBehaviour obj) where T : class
	{
		return null;
	}

	public static T FindObject<T>(bool warnIfNotFound = true) where T : class
	{
		return null;
	}

	public static T FindInThisOrParent<T>(Transform t, Func<T, bool> predicate) where T : Component
	{
		return null;
	}

	public static T FindInParents<T>(this MonoBehaviour obj, Func<T, bool> predicate) where T : Component
	{
		return null;
	}

	public static T FindComponentInThisOrParents<T>(this MonoBehaviour obj) where T : Component
	{
		return null;
	}

	public static T FindComponentInThisOrParents<T>(Transform t) where T : Component
	{
		return null;
	}

	public static string GetLongName(Transform transform)
	{
		return null;
	}

	public static string GetLongNameList(Component[] components)
	{
		return null;
	}

	public static void Bar(string text, float ratio, int offset, Color color)
	{
	}

	public static DateTime StringToDateTime(string value, DateTime defaultValue)
	{
		return default;
	}

	private static int GetXorRandomValueForThisSession()
	{
		return 0;
	}

	public static int EncryptDecryptXORValue(this int value)
	{
		return 0;
	}

	private static string GetIntBinaryString(int n)
	{
		return null;
	}

	public static void DebugStar(Vector3 position, float radius, Color color, float duration)
	{
	}

	public static string GetContryCodeFromLocale(string deviceLocale)
	{
		return null;
	}

	public static bool IsEnum(this Type type)
	{
		return false;
	}

	public static Attribute GetCustomAttribute(Type type, Type attributeType)
	{
		return null;
	}

	public static bool IsInterface(this Type type)
	{
		return false;
	}

	public static Type BaseType(this Type type)
	{
		return null;
	}

	public static TOutput[] ConvertAll<TInput, TOutput>(TInput[] array, Converter<TInput, TOutput> converter)
	{
		return null;
	}

	public static void ThreadSleep(TimeSpan timeSpan)
	{
	}

	public static float GetAspectRatio()
	{
		return 0f;
	}
}
