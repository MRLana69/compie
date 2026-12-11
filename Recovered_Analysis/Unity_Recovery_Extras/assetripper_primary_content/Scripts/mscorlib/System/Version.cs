using System.Text;

namespace System;

[Serializable]
public sealed class Version : ICloneable, IComparable, IComparable<Version>, IEquatable<Version>
{
	internal enum ParseFailureKind
	{
		ArgumentNullException = 0,
		ArgumentException = 1,
		ArgumentOutOfRangeException = 2,
		FormatException = 3
	}

	internal struct VersionResult
	{
		internal Version m_parsedVersion;

		internal ParseFailureKind m_failure;

		internal string m_exceptionArgument;

		internal string m_argumentName;

		internal bool m_canThrow;

		internal void Init(string argumentName, bool canThrow)
		{
		}

		internal void SetFailure(ParseFailureKind failure)
		{
		}

		internal void SetFailure(ParseFailureKind failure, string argument)
		{
		}

		internal Exception GetVersionParseException()
		{
			return null;
		}
	}

	private int _Major;

	private int _Minor;

	private int _Build;

	private int _Revision;

	private static readonly char[] SeparatorsArray;

	private const int ZERO_CHAR_VALUE = 48;

	public int Major => 0;

	public int Minor => 0;

	public int Build => 0;

	public int Revision => 0;

	public Version(int major, int minor, int build, int revision)
	{
	}

	public Version(int major, int minor, int build)
	{
	}

	public Version(int major, int minor)
	{
	}

	public Version(string version)
	{
	}

	public Version()
	{
	}

	public object Clone()
	{
		return null;
	}

	public int CompareTo(object version)
	{
		return 0;
	}

	public int CompareTo(Version value)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(Version obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(int fieldCount)
	{
		return null;
	}

	private static void AppendPositiveNumber(int num, StringBuilder sb)
	{
	}

	public static Version Parse(string input)
	{
		return null;
	}

	public static bool TryParse(string input, out Version result)
	{
		result = null;
		return false;
	}

	private static bool TryParseVersion(string version, ref VersionResult result)
	{
		return false;
	}

	private static bool TryParseComponent(string component, string componentName, ref VersionResult result, out int parsedComponent)
	{
		parsedComponent = default;
		return false;
	}

	public static bool operator ==(Version v1, Version v2)
	{
		return false;
	}

	public static bool operator !=(Version v1, Version v2)
	{
		return false;
	}

	public static bool operator <(Version v1, Version v2)
	{
		return false;
	}
}
