using System;
using UnityEngine;

namespace Kiloo.Common.Extensions
{
	public static class MiscExtensions
	{
		public static void Destroy(this UnityEngine.Object obj)
		{
		}

		public static void KillChildren(this Transform trans)
		{
		}

		public static void Kill(this GameObject go)
		{
		}

		public static string UnifyNewlines(this string content)
		{
			return null;
		}

		public static string UnifyNewlines(this string content, string newline)
		{
			return null;
		}

		public static bool TryParseHexToColor(this string hexString, out Color color)
		{
			color = default;
			return false;
		}

		public static Color ToColor(this string s)
		{
			return default;
		}

		public static string ToHex(this Color color)
		{
			return null;
		}

		public static string ToUIHex(this Color color)
		{
			return null;
		}

		public static string ToHex(this Color32 color)
		{
			return null;
		}

		public static string ToUIHex(this Color32 color)
		{
			return null;
		}

		public static Color WithAlpha(this Color c, float a)
		{
			return default;
		}

		public static Color NormalizeRGB(this Color color)
		{
			return default;
		}

		public static TEnum ToEnum<TEnum>(this string strEnumValue, TEnum defaultValue)
		{
			return default;
		}

		public static T SafeInvoke<T>(this Func<T> f)
		{
			return default;
		}

		public static void SafeInvoke(this Action action)
		{
		}

		public static void SafeInvoke<T>(this Action<T> action, T argument)
		{
		}

		public static void SafeInvoke<T1, T2>(this Action<T1, T2> action, T1 argument1, T2 argument2)
		{
		}

		public static void SafeInvoke<T1, T2, T3>(this Action<T1, T2, T3> action, T1 argument1, T2 argument2, T3 argument3)
		{
		}

		public static void SafeInvoke<T1, T2, T3, T4>(this Action<T1, T2, T3, T4> action, T1 argument1, T2 argument2, T3 argument3, T4 argument4)
		{
		}

		public static string NicifyTimeString(this TimeSpan ts)
		{
			return null;
		}

		public static string NicifyTimeStringSubwayStyle(this TimeSpan ts)
		{
			return null;
		}

		public static Texture2D Circle(this Texture2D tex, int x, int y, int r, Color color)
		{
			return null;
		}

		public static string FormatSI(this int num)
		{
			return null;
		}
	}
}
