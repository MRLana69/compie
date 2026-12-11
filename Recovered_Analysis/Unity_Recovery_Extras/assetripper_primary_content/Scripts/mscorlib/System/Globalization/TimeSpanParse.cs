namespace System.Globalization;

internal static class TimeSpanParse
{
	private enum TimeSpanThrowStyle
	{
		None = 0,
		All = 1
	}

	private enum ParseFailureKind
	{
		None = 0,
		ArgumentNull = 1,
		Format = 2,
		FormatWithParameter = 3,
		Overflow = 4
	}

	[Flags]
	private enum TimeSpanStandardStyles
	{
		None = 0,
		Invariant = 1,
		Localized = 2,
		RequireFull = 4,
		Any = Invariant | Localized
	}

	private enum TTT
	{
		None = 0,
		End = 1,
		Num = 2,
		Sep = 3,
		NumOverflow = 4
	}

	private struct TimeSpanToken(int number)
	{
		internal TTT ttt = TTT.None;

		internal int num = 0;

		internal int zeroes = 0;

		internal string sep = null;

		public bool IsInvalidNumber(int maxValue, int maxPrecision)
		{
			return false;
		}
	}

	private struct TimeSpanTokenizer
	{
		private int m_pos;

		private string m_value;

		internal bool EOL => false;

		internal char NextChar => '\0';

		internal char CurrentChar => '\0';

		internal void Init(string input)
		{
		}

		internal void Init(string input, int startPosition)
		{
		}

		internal TimeSpanToken GetNextToken()
		{
			return default;
		}
	}

	private struct TimeSpanRawInfo
	{
		internal TTT lastSeenTTT;

		internal int tokenCount;

		internal int SepCount;

		internal int NumCount;

		internal string[] literals;

		internal TimeSpanToken[] numbers;

		private TimeSpanFormat.FormatLiterals m_posLoc;

		private TimeSpanFormat.FormatLiterals m_negLoc;

		private bool m_posLocInit;

		private bool m_negLocInit;

		private string m_fullPosPattern;

		private string m_fullNegPattern;

		internal TimeSpanFormat.FormatLiterals PositiveInvariant => default;

		internal TimeSpanFormat.FormatLiterals NegativeInvariant => default;

		internal TimeSpanFormat.FormatLiterals PositiveLocalized => default;

		internal TimeSpanFormat.FormatLiterals NegativeLocalized => default;

		internal bool FullAppCompatMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool PartialAppCompatMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullDMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullHMMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullDHMMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullHMSMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullDHMSMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal bool FullHMSFMatch(TimeSpanFormat.FormatLiterals pattern)
		{
			return false;
		}

		internal void Init(DateTimeFormatInfo dtfi)
		{
		}

		internal bool ProcessToken(ref TimeSpanToken tok, ref TimeSpanResult result)
		{
			return false;
		}

		private bool AddSep(string sep, ref TimeSpanResult result)
		{
			return false;
		}

		private bool AddNum(TimeSpanToken num, ref TimeSpanResult result)
		{
			return false;
		}
	}

	private struct TimeSpanResult
	{
		internal TimeSpan parsedTimeSpan;

		internal TimeSpanThrowStyle throwStyle;

		internal ParseFailureKind m_failure;

		internal string m_failureMessageID;

		internal object m_failureMessageFormatArgument;

		internal string m_failureArgumentName;

		internal void Init(TimeSpanThrowStyle canThrow)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string failureMessageID)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName)
		{
		}

		internal Exception GetTimeSpanParseException()
		{
			return null;
		}
	}

	private static readonly TimeSpanToken zero;

	private static bool TryTimeToTicks(bool positive, TimeSpanToken days, TimeSpanToken hours, TimeSpanToken minutes, TimeSpanToken seconds, TimeSpanToken fraction, out long result)
	{
		result = default;
		return false;
	}

	internal static TimeSpan Parse(string input, IFormatProvider formatProvider)
	{
		return default;
	}

	private static bool TryParseTimeSpan(string input, TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanResult result)
	{
		return false;
	}

	private static bool ProcessTerminalState(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result)
	{
		return false;
	}

	private static bool ProcessTerminal_DHMSF(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result)
	{
		return false;
	}

	private static bool ProcessTerminal_HMS_F_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result)
	{
		return false;
	}

	private static bool ProcessTerminal_HM_S_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result)
	{
		return false;
	}

	private static bool ProcessTerminal_HM(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result)
	{
		return false;
	}

	private static bool ProcessTerminal_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result)
	{
		return false;
	}
}
