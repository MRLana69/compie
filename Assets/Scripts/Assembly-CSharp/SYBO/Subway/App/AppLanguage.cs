using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace SYBO.Subway.App
{
	public class AppLanguage
	{
		public static string[] AvailableLanguages;

		public const string FallbackLanguage = "en";

		public const string FallbackRegion = "us";

		private const string ChineseSpeaking = "zh";

		private const string ChineseFallback = "zh_CN";

		private const char Underscore = '_';

		private const char Separator = '-';

		public CultureInfo DeviceCultureInfo;

		public string DeviceRegion;

		private static Dictionary<string, string> JavaDeprecatedCodes;

		private CultureInfo GetLanguageFromDevice()
		{
			return null;
		}

		private CultureInfo GetCultureInfo(SystemLanguage language)
		{
			return null;
		}

		private CultureInfo GetCultureInfo(string language)
		{
			return null;
		}

		private string Sanitize(string baseValue)
		{
			return null;
		}

		private string SanitizeChinese(string baseValue)
		{
			return null;
		}

		private string GetLanguage()
		{
			return null;
		}

		private string GetLanguageID()
		{
			return null;
		}
	}
}
