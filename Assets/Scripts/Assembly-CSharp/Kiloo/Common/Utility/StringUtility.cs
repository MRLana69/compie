using System;
using System.Collections.Generic;

namespace Kiloo.Common.Utility
{
	public static class StringUtility
	{
		public enum MatchType
		{
			Is = 0,
			EndsWith = 1,
			BeginsWith = 2,
			Contains = 3
		}

		public static bool Match(string str, string pattern, MatchType matchType, bool ignoreCase)
		{
			return false;
		}

		public static string ArrayToString<MyType>(MyType[] array, string seperator = ", ")
		{
			return null;
		}

		public static void ValidateEnumValueString(Type enumType, string enumValueString, bool mayBeNullOrEmpty, string varName)
		{
		}

		public static int NonEscapedIndexOf(string text, int startIndex, char ch)
		{
			return 0;
		}

		public static int GetNextKeyValuePair(string text, int startIndex, out string key, out string value)
		{
			key = null;
			value = null;
			return 0;
		}

		public static Dictionary<string, string> ParseProperties(string text)
		{
			return null;
		}

		public static string FormatProperties(Dictionary<string, string> props)
		{
			return null;
		}

		public static string[][] ParseSets(string setsString)
		{
			return null;
		}

		public static string ToHexString(byte[] bytes, bool lowerCase = false)
		{
			return null;
		}

		private static int ParseHexDigit(char c)
		{
			return 0;
		}

		public static byte[] FromHexString(string hex)
		{
			return null;
		}
	}
}
