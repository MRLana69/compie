namespace System.Globalization;

public static class CharUnicodeInfo
{
	internal static class Debug
	{
		internal static void Assert(bool condition, string message)
		{
		}
	}

	private static ushort[] s_pCategoryLevel1Index;

	private static byte[] s_pCategoriesValue;

	private static ushort[] s_pNumericLevel1Index;

	private static byte[] s_pNumericValues;

	private static ushort[] s_pDigitValues;

	internal static int InternalConvertToUtf32(string s, int index)
	{
		return 0;
	}

	internal static bool IsWhiteSpace(string s, int index)
	{
		return false;
	}

	internal static bool IsWhiteSpace(char c)
	{
		return false;
	}

	public static UnicodeCategory GetUnicodeCategory(char ch)
	{
		return UnicodeCategory.UppercaseLetter;
	}

	public static UnicodeCategory GetUnicodeCategory(string s, int index)
	{
		return UnicodeCategory.UppercaseLetter;
	}

	internal static UnicodeCategory InternalGetUnicodeCategory(int ch)
	{
		return UnicodeCategory.UppercaseLetter;
	}

	internal static byte InternalGetCategoryValue(int ch, int offset)
	{
		return 0;
	}

	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index)
	{
		return UnicodeCategory.UppercaseLetter;
	}
}
