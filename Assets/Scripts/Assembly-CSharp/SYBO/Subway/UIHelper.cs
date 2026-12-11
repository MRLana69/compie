using System;
using UnityEngine;

namespace SYBO.Subway
{
	public static class UIHelper
	{
		private const string ColorTag = "<color=#{0}>";

		private const string ColorTagClose = "</color>";

		private const string LinkFormat = "<link={0}>{1}</link>";

		public static string FormatTimeAgo(TimeSpan previous, TimeSpan current, int showNumbers = 1)
		{
			return null;
		}

		public static bool TryFormatTime(TimeSpan previous, TimeSpan current, out string result, int showNumbers = 2)
		{
			result = null;
			return false;
		}

		public static bool TryFormatTime(float previousTimeLeft, float currentTimeLeft, out string result, int showNumbers = 2)
		{
			result = null;
			return false;
		}

		public static string FormatTime(float timeLeft)
		{
			return null;
		}

		public static string ColorText(string text, Color color)
		{
			return null;
		}

		public static string FormatLink(string url, string name)
		{
			return null;
		}
	}
}
