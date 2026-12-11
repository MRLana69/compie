using System;
using System.Collections.Generic;

namespace Kiloo.Common.Extensions
{
	public static class StringExtensions
	{
		public static string FilterWhiteSpaces(this string input)
		{
			return null;
		}

		public static string Populate(this string str, params object[] args)
		{
			return null;
		}

		public static string Format(this string str, params object[] args)
		{
			return null;
		}

		public static bool IsNullOrEmpty(this string str)
		{
			return false;
		}

		public static bool IsNullOrWhiteSpace(this string str)
		{
			return false;
		}

		public static string ToTitleCase(this string str)
		{
			return null;
		}

		public static bool Contains(this string haystack, string needle, StringComparison comp = StringComparison.Ordinal)
		{
			return false;
		}

		public static bool IsOneOf(this string needle, IEnumerable<string> haystack)
		{
			return false;
		}

		public static bool IsOneOf(this string needle, params string[] haystack)
		{
			return false;
		}

		public static string ToLowerString(this object obj)
		{
			return null;
		}

		public static string ToYesNoString(this bool value)
		{
			return null;
		}
	}
}
