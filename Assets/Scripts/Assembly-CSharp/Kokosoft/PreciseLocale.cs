using UnityEngine;

namespace Kokosoft
{
	public class PreciseLocale
	{
		private interface PlatformBridge
		{
			string GetRegion();

			string GetLanguage();

			string GetLanguageID();

			string GetCurrencyCode();

			string GetCurrencySymbol();
		}

		private class EditorBridge : PlatformBridge
		{
			public string GetRegion()
			{
				return null;
			}

			public string GetLanguage()
			{
				return null;
			}

			public string GetLanguageID()
			{
				return null;
			}

			public string GetCurrencyCode()
			{
				return null;
			}

			public string GetCurrencySymbol()
			{
				return null;
			}
		}

		private class PreciseLocaleAndroid : PlatformBridge
		{
			private static AndroidJavaClass _preciseLocale;

			public string GetRegion()
			{
				return null;
			}

			public string GetLanguage()
			{
				return null;
			}

			public string GetLanguageID()
			{
				return null;
			}

			public string GetCurrencyCode()
			{
				return null;
			}

			public string GetCurrencySymbol()
			{
				return null;
			}
		}

		private static PlatformBridge _platform;

		private static PlatformBridge platform => null;

		public static string GetRegion()
		{
			return null;
		}

		public static string GetLanguageID()
		{
			return null;
		}

		public static string GetLanguage()
		{
			return null;
		}

		public static string GetCurrencyCode()
		{
			return null;
		}

		public static string GetCurrencySymbol()
		{
			return null;
		}
	}
}
