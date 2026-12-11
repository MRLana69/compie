namespace SYBO.Common
{
	public static class StringExtensions
	{
		private const char NonBreakingSpace = 'ÿ';

		private const char NonSpacingMark = '\u00a0';

		private const char Space = ' ';

		public static string WithoutNonBreakingSpaces(this string rawValue)
		{
			return null;
		}

		public static string ToCamelCase(this string original)
		{
			return null;
		}

		public static string ToPascalCase(this string original)
		{
			return null;
		}

		public static bool IsEqualsIgnoreCasing(this string original, string other)
		{
			return false;
		}
	}
}
