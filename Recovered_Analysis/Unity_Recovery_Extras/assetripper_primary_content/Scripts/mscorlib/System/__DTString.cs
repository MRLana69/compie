using System.Globalization;

namespace System;

internal struct __DTString
{
	internal string Value = null;

	internal int Index = 0;

	internal int len = 0;

	internal char m_current = '\0';

	private CompareInfo m_info = null;

	private bool m_checkDigitToken = false;

	private static char[] WhiteSpaceChecks;

	internal CompareInfo CompareInfo => null;

	internal __DTString(string str, DateTimeFormatInfo dtfi, bool checkDigitToken)
	{
	}

	internal __DTString(string str, DateTimeFormatInfo dtfi)
	{
	}

	internal bool GetNext()
	{
		return false;
	}

	internal bool AtEnd()
	{
		return false;
	}

	internal bool Advance(int count)
	{
		return false;
	}

	internal void GetRegularToken(out TokenType tokenType, out int tokenValue, DateTimeFormatInfo dtfi)
	{
		tokenType = default;
		tokenValue = default;
	}

	internal TokenType GetSeparatorToken(DateTimeFormatInfo dtfi, out int indexBeforeSeparator, out char charBeforeSeparator)
	{
		indexBeforeSeparator = default;
		charBeforeSeparator = default;
		return (TokenType)0;
	}

	internal bool MatchSpecifiedWord(string target)
	{
		return false;
	}

	internal bool MatchSpecifiedWord(string target, int endIndex)
	{
		return false;
	}

	internal bool MatchSpecifiedWords(string target, bool checkWordBoundary, ref int matchLength)
	{
		return false;
	}

	internal bool Match(string str)
	{
		return false;
	}

	internal bool Match(char ch)
	{
		return false;
	}

	internal int MatchLongestWords(string[] words, ref int maxMatchStrLen)
	{
		return 0;
	}

	internal int GetRepeatCount()
	{
		return 0;
	}

	internal bool GetNextDigit()
	{
		return false;
	}

	internal char GetChar()
	{
		return '\0';
	}

	internal int GetDigit()
	{
		return 0;
	}

	internal void SkipWhiteSpaces()
	{
	}

	internal bool SkipWhiteSpaceCurrent()
	{
		return false;
	}

	internal void TrimTail()
	{
	}

	internal void RemoveTrailingInQuoteSpaces()
	{
	}

	internal void RemoveLeadingInQuoteSpaces()
	{
	}

	internal DTSubString GetSubString()
	{
		return default;
	}

	internal void ConsumeSubString(DTSubString sub)
	{
	}
}
