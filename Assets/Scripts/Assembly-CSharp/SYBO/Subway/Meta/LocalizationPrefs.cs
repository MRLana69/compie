using System.Globalization;

namespace SYBO.Subway.Meta
{
	public static class LocalizationPrefs
	{
		private const string _languagePrefsKey = "SYBO.Components.Localization.LocalizationPrefs.Language";

		public static bool HasSavedLanguage => false;

		public static CultureInfo Language
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
