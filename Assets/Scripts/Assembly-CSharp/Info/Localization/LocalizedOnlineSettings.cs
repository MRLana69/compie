using System.Collections.Generic;

namespace Info.Localization
{
	public class LocalizedOnlineSettings
	{
		private readonly string _defaultLocale;

		private readonly string _combinedLocale;

		private readonly OnlineSettingsData _data;

		public string loadScreenTitle => null;

		public UserTip[] userTips => null;

		public string latestVersionChangelog => null;

		public LocalizedOnlineSettings(OnlineSettingsData data)
		{
		}

		public string getLinkLocalizedTitle(string Id)
		{
			return null;
		}

		public string getLinkLocalizedButtonString(string Id)
		{
			return null;
		}

		private T FetchOrDefault<T>(IDictionary<string, T> localizedFieldValue)
		{
			return default;
		}
	}
}
