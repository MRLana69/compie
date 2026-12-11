using System;
using System.Collections.Generic;
using System.IO;

namespace Newtonsoft.Json.Utilities;

internal static class StringUtils
{
	public static bool IsNullOrEmpty(string value)
	{
		return false;
	}

	public static string FormatWith(this string format, IFormatProvider provider, object arg0)
	{
		return null;
	}

	public static string FormatWith(this string format, IFormatProvider provider, object arg0, object arg1)
	{
		return null;
	}

	public static string FormatWith(this string format, IFormatProvider provider, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public static string FormatWith(this string format, IFormatProvider provider, object arg0, object arg1, object arg2, object arg3)
	{
		return null;
	}

	private static string FormatWith(this string format, IFormatProvider provider, params object[] args)
	{
		return null;
	}

	public static StringWriter CreateStringWriter(int capacity)
	{
		return null;
	}

	public static void ToCharAsUnicode(char c, char[] buffer)
	{
	}

	public static TSource ForgivingCaseSensitiveFind<TSource>(this IEnumerable<TSource> source, Func<TSource, string> valueSelector, string testValue)
	{
		return default;
	}

	public static string ToCamelCase(string s)
	{
		return null;
	}

	private static char ToLower(char c)
	{
		return '\0';
	}

	public static bool IsHighSurrogate(char c)
	{
		return false;
	}

	public static bool IsLowSurrogate(char c)
	{
		return false;
	}

	public static bool StartsWith(this string source, char value)
	{
		return false;
	}

	public static bool EndsWith(this string source, char value)
	{
		return false;
	}

	public static string Trim(this string s, int start, int length)
	{
		return null;
	}
}
