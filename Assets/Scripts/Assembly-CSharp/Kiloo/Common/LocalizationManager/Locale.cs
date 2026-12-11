namespace Kiloo.Common.LocalizationManager
{
	public class Locale
	{
		public enum LocaleType
		{
			Language = 0,
			LanguageAndRegion = 1
		}

		public readonly LocaleType localeType;

		public readonly string language;

		public readonly string region;

		public readonly string[] extraRegions;

		public readonly string combined;

		public readonly string nativeName;

		private Locale(string language, string region, string[] extraRegions, string nativeName)
		{
		}

		private bool IsValid()
		{
			return false;
		}

		public static Locale Create(string language, string region = null, string[] extraRegions = null, string nativeName = null)
		{
			return null;
		}

		private string GetLanguageCode()
		{
			return null;
		}

		public static bool TryParse(string input, out Locale locale)
		{
			locale = null;
			return false;
		}

		public static Locale Parse(string input)
		{
			return null;
		}

		public static bool operator ==(Locale loc1, Locale loc2)
		{
			return false;
		}

		public static bool operator !=(Locale loc1, Locale loc2)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
