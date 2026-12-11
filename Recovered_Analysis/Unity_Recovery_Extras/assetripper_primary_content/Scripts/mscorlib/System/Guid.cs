using System.Security.Cryptography;

namespace System;

[Serializable]
public struct Guid : IFormattable, IComparable, IComparable<Guid>, IEquatable<Guid>
{
	[Flags]
	private enum GuidStyles
	{
		None = 0,
		AllowParenthesis = 1,
		AllowBraces = 2,
		AllowDashes = 4,
		AllowHexPrefix = 8,
		RequireParenthesis = 0x10,
		RequireBraces = 0x20,
		RequireDashes = 0x40,
		RequireHexPrefix = 0x80,
		HexFormat = RequireBraces | RequireHexPrefix,
		NumberFormat = 0,
		DigitFormat = RequireDashes,
		BraceFormat = RequireBraces | RequireDashes,
		ParenthesisFormat = RequireParenthesis | RequireDashes,
		Any = AllowParenthesis | AllowBraces | AllowDashes | AllowHexPrefix
	}

	private enum GuidParseThrowStyle
	{
		None = 0,
		All = 1,
		AllButOverflow = 2
	}

	private enum ParseFailureKind
	{
		None = 0,
		ArgumentNull = 1,
		Format = 2,
		FormatWithParameter = 3,
		NativeException = 4,
		FormatWithInnerException = 5
	}

	private struct GuidResult
	{
		internal Guid parsedGuid;

		internal GuidParseThrowStyle throwStyle;

		internal ParseFailureKind m_failure;

		internal string m_failureMessageID;

		internal object m_failureMessageFormatArgument;

		internal string m_failureArgumentName;

		internal Exception m_innerException;

		internal void Init(GuidParseThrowStyle canThrow)
		{
		}

		internal void SetFailure(Exception nativeException)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string failureMessageID)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName, Exception innerException)
		{
		}

		internal Exception GetGuidParseException()
		{
			return null;
		}
	}

	public static readonly Guid Empty;

	private int _a = 0;

	private short _b = 0;

	private short _c = 0;

	private byte _d = 0;

	private byte _e = 0;

	private byte _f = 0;

	private byte _g = 0;

	private byte _h = 0;

	private byte _i = 0;

	private byte _j = 0;

	private byte _k = 0;

	private static object _rngAccess;

	private static RandomNumberGenerator _rng;

	private static RandomNumberGenerator _fastRng;

	public Guid(byte[] b)
	{
	}

	public Guid(int a, short b, short c, byte[] d)
	{
	}

	public Guid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
	{
	}

	public Guid(string g)
	{
	}

	public static Guid Parse(string input)
	{
		return default;
	}

	public static bool TryParse(string input, out Guid result)
	{
		result = default;
		return false;
	}

	public static bool TryParseExact(string input, string format, out Guid result)
	{
		result = default;
		return false;
	}

	private static bool TryParseGuid(string g, GuidStyles flags, ref GuidResult result)
	{
		return false;
	}

	private static bool TryParseGuidWithHexPrefix(string guidString, ref GuidResult result)
	{
		return false;
	}

	private static bool TryParseGuidWithNoStyle(string guidString, ref GuidResult result)
	{
		return false;
	}

	private static bool TryParseGuidWithDashes(string guidString, ref GuidResult result)
	{
		return false;
	}

	private static bool StringToShort(string str, int requiredLength, int flags, out short result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private unsafe static bool StringToShort(string str, int* parsePos, int requiredLength, int flags, out short result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private static bool StringToInt(string str, int requiredLength, int flags, out int result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private static bool StringToInt(string str, ref int parsePos, int requiredLength, int flags, out int result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private unsafe static bool StringToInt(string str, int* parsePos, int requiredLength, int flags, out int result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private static bool StringToLong(string str, ref int parsePos, int flags, out long result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private unsafe static bool StringToLong(string str, int* parsePos, int flags, out long result, ref GuidResult parseResult)
	{
		result = default;
		return false;
	}

	private static string EatAllWhitespace(string str)
	{
		return null;
	}

	private static bool IsHexPrefix(string str, int i)
	{
		return false;
	}

	public byte[] ToByteArray()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public bool Equals(Guid g)
	{
		return false;
	}

	private int GetResult(uint me, uint them)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(Guid value)
	{
		return 0;
	}

	public static bool operator ==(Guid a, Guid b)
	{
		return false;
	}

	public string ToString(string format)
	{
		return null;
	}

	private static char HexToChar(int a)
	{
		return '\0';
	}

	private unsafe static int HexsToChars(char* guidChars, int offset, int a, int b)
	{
		return 0;
	}

	private unsafe static int HexsToChars(char* guidChars, int offset, int a, int b, bool hex)
	{
		return 0;
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public static Guid NewGuid()
	{
		return default;
	}
}
