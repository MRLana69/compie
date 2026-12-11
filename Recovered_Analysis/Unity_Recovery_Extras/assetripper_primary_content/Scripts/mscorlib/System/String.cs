using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System;

[Serializable]
public sealed class String : IComparable, ICloneable, IConvertible, IEnumerable, IComparable<string>, IEnumerable<char>, IEquatable<string>
{
	[NonSerialized]
	private int m_stringLength;

	[NonSerialized]
	private char m_firstChar;

	private const int TrimHead = 0;

	private const int TrimTail = 1;

	private const int TrimBoth = 2;

	public static readonly string Empty;

	private const int charPtrAlignConst = 1;

	private const int alignConst = 3;

	// C# has no syntax for parameterized property 'Chars'.
	public char get_Chars(int index)
	{
		return '\0';
	}

	public int Length => 0;

	public static string Join(string separator, params string[] value)
	{
		return null;
	}

	public static string Join<T>(string separator, IEnumerable<T> values)
	{
		return null;
	}

	public static string Join(string separator, IEnumerable<string> values)
	{
		return null;
	}

	public static string Join(string separator, string[] value, int startIndex, int count)
	{
		return null;
	}

	private static int CompareOrdinalIgnoreCaseHelper(string strA, string strB)
	{
		return 0;
	}

	private static bool EqualsHelper(string strA, string strB)
	{
		return false;
	}

	private static int CompareOrdinalHelper(string strA, string strB)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(string value)
	{
		return false;
	}

	public bool Equals(string value, StringComparison comparisonType)
	{
		return false;
	}

	public static bool Equals(string a, string b)
	{
		return false;
	}

	public static bool Equals(string a, string b, StringComparison comparisonType)
	{
		return false;
	}

	public static bool operator ==(string a, string b)
	{
		return false;
	}

	public static bool operator !=(string a, string b)
	{
		return false;
	}

	public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
	{
	}

	public char[] ToCharArray()
	{
		return null;
	}

	public static bool IsNullOrEmpty(string value)
	{
		return false;
	}

	public static bool IsNullOrWhiteSpace(string value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal int GetLegacyNonRandomizedHashCode()
	{
		return 0;
	}

	public string[] Split(params char[] separator)
	{
		return null;
	}

	public string[] Split(char[] separator, int count)
	{
		return null;
	}

	public string[] Split(char[] separator, StringSplitOptions options)
	{
		return null;
	}

	public string[] Split(char[] separator, int count, StringSplitOptions options)
	{
		return null;
	}

	internal string[] SplitInternal(char[] separator, int count, StringSplitOptions options)
	{
		return null;
	}

	public string[] Split(string[] separator, StringSplitOptions options)
	{
		return null;
	}

	public string[] Split(string[] separator, int count, StringSplitOptions options)
	{
		return null;
	}

	private string[] InternalSplitKeepEmptyEntries(int[] sepList, int[] lengthList, int numReplaces, int count)
	{
		return null;
	}

	private string[] InternalSplitOmitEmptyEntries(int[] sepList, int[] lengthList, int numReplaces, int count)
	{
		return null;
	}

	private int MakeSeparatorList(char[] separator, ref int[] sepList)
	{
		return 0;
	}

	private int MakeSeparatorList(string[] separators, ref int[] sepList, ref int[] lengthList)
	{
		return 0;
	}

	public string Substring(int startIndex)
	{
		return null;
	}

	public string Substring(int startIndex, int length)
	{
		return null;
	}

	private string InternalSubString(int startIndex, int length)
	{
		return null;
	}

	public string Trim(params char[] trimChars)
	{
		return null;
	}

	public string TrimStart(params char[] trimChars)
	{
		return null;
	}

	public string TrimEnd(params char[] trimChars)
	{
		return null;
	}

	public unsafe String(char* value)
	{
	}

	public unsafe String(char* value, int startIndex, int length)
	{
	}

	public unsafe String(sbyte* value, int startIndex, int length, Encoding enc)
	{
	}

	internal unsafe static string CreateStringFromEncoding(byte* bytes, int byteLength, Encoding encoding)
	{
		return null;
	}

	public string Normalize(NormalizationForm normalizationForm)
	{
		return null;
	}

	internal static string FastAllocateString(int length)
	{
		return null;
	}

	private static void FillStringChecked(string dest, int destPos, string src)
	{
	}

	public String(char[] value, int startIndex, int length)
	{
	}

	public String(char[] value)
	{
	}

	internal unsafe static void wstrcpy(char* dmem, char* smem, int charCount)
	{
	}

	private string CtorCharArray(char[] value)
	{
		return null;
	}

	private string CtorCharArrayStartLength(char[] value, int startIndex, int length)
	{
		return null;
	}

	private unsafe static int wcslen(char* ptr)
	{
		return 0;
	}

	private unsafe string CtorCharPtr(char* ptr)
	{
		return null;
	}

	private unsafe string CtorCharPtrStartLength(char* ptr, int startIndex, int length)
	{
		return null;
	}

	public String(char c, int count)
	{
	}

	public static int Compare(string strA, string strB)
	{
		return 0;
	}

	public static int Compare(string strA, string strB, bool ignoreCase)
	{
		return 0;
	}

	public static int Compare(string strA, string strB, StringComparison comparisonType)
	{
		return 0;
	}

	public static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture)
	{
		return 0;
	}

	public static int Compare(string strA, int indexA, string strB, int indexB, int length, CultureInfo culture, CompareOptions options)
	{
		return 0;
	}

	public static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(string strB)
	{
		return 0;
	}

	public static int CompareOrdinal(string strA, string strB)
	{
		return 0;
	}

	public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length)
	{
		return 0;
	}

	public bool Contains(string value)
	{
		return false;
	}

	public bool EndsWith(string value)
	{
		return false;
	}

	public bool EndsWith(string value, StringComparison comparisonType)
	{
		return false;
	}

	internal bool EndsWith(char value)
	{
		return false;
	}

	public int IndexOf(char value)
	{
		return 0;
	}

	public int IndexOf(char value, int startIndex)
	{
		return 0;
	}

	public int IndexOfAny(char[] anyOf)
	{
		return 0;
	}

	public int IndexOfAny(char[] anyOf, int startIndex)
	{
		return 0;
	}

	public int IndexOf(string value)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex)
	{
		return 0;
	}

	public int IndexOf(string value, StringComparison comparisonType)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex, StringComparison comparisonType)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
	{
		return 0;
	}

	public int LastIndexOf(char value)
	{
		return 0;
	}

	public int LastIndexOf(char value, int startIndex)
	{
		return 0;
	}

	public int LastIndexOfAny(char[] anyOf)
	{
		return 0;
	}

	public int LastIndexOfAny(char[] anyOf, int startIndex)
	{
		return 0;
	}

	public int LastIndexOf(string value)
	{
		return 0;
	}

	public int LastIndexOf(string value, StringComparison comparisonType)
	{
		return 0;
	}

	public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
	{
		return 0;
	}

	public string PadLeft(int totalWidth, char paddingChar)
	{
		return null;
	}

	public string PadRight(int totalWidth, char paddingChar)
	{
		return null;
	}

	public bool StartsWith(string value)
	{
		return false;
	}

	public bool StartsWith(string value, StringComparison comparisonType)
	{
		return false;
	}

	public bool StartsWith(string value, bool ignoreCase, CultureInfo culture)
	{
		return false;
	}

	public string ToLower()
	{
		return null;
	}

	public string ToLower(CultureInfo culture)
	{
		return null;
	}

	public string ToLowerInvariant()
	{
		return null;
	}

	public string ToUpper()
	{
		return null;
	}

	public string ToUpper(CultureInfo culture)
	{
		return null;
	}

	public string ToUpperInvariant()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	public object Clone()
	{
		return null;
	}

	private static bool IsBOMWhitespace(char c)
	{
		return false;
	}

	public string Trim()
	{
		return null;
	}

	private string TrimHelper(int trimType)
	{
		return null;
	}

	private string TrimHelper(char[] trimChars, int trimType)
	{
		return null;
	}

	private string CreateTrimmedString(int start, int end)
	{
		return null;
	}

	public string Insert(int startIndex, string value)
	{
		return null;
	}

	public string Replace(char oldChar, char newChar)
	{
		return null;
	}

	public string Replace(string oldValue, string newValue)
	{
		return null;
	}

	public string Remove(int startIndex, int count)
	{
		return null;
	}

	public static string Format(string format, object arg0)
	{
		return null;
	}

	public static string Format(string format, object arg0, object arg1)
	{
		return null;
	}

	public static string Format(string format, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public static string Format(string format, params object[] args)
	{
		return null;
	}

	public static string Format(IFormatProvider provider, string format, object arg0)
	{
		return null;
	}

	public static string Format(IFormatProvider provider, string format, object arg0, object arg1)
	{
		return null;
	}

	public static string Format(IFormatProvider provider, string format, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public static string Format(IFormatProvider provider, string format, params object[] args)
	{
		return null;
	}

	private static string FormatHelper(IFormatProvider provider, string format, ParamsArray args)
	{
		return null;
	}

	public static string Copy(string str)
	{
		return null;
	}

	public static string Concat(object arg0, object arg1)
	{
		return null;
	}

	public static string Concat(object arg0, object arg1, object arg2)
	{
		return null;
	}

	public static string Concat(params object[] args)
	{
		return null;
	}

	public static string Concat(string str0, string str1)
	{
		return null;
	}

	public static string Concat(string str0, string str1, string str2)
	{
		return null;
	}

	public static string Concat(string str0, string str1, string str2, string str3)
	{
		return null;
	}

	private static string ConcatArray(string[] values, int totalLength)
	{
		return null;
	}

	public static string Concat(params string[] values)
	{
		return null;
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}

	bool IConvertible.ToBoolean(IFormatProvider provider)
	{
		return false;
	}

	char IConvertible.ToChar(IFormatProvider provider)
	{
		return '\0';
	}

	sbyte IConvertible.ToSByte(IFormatProvider provider)
	{
		return 0;
	}

	byte IConvertible.ToByte(IFormatProvider provider)
	{
		return 0;
	}

	short IConvertible.ToInt16(IFormatProvider provider)
	{
		return 0;
	}

	ushort IConvertible.ToUInt16(IFormatProvider provider)
	{
		return 0;
	}

	int IConvertible.ToInt32(IFormatProvider provider)
	{
		return 0;
	}

	uint IConvertible.ToUInt32(IFormatProvider provider)
	{
		return 0u;
	}

	long IConvertible.ToInt64(IFormatProvider provider)
	{
		return 0L;
	}

	ulong IConvertible.ToUInt64(IFormatProvider provider)
	{
		return 0uL;
	}

	float IConvertible.ToSingle(IFormatProvider provider)
	{
		return 0f;
	}

	double IConvertible.ToDouble(IFormatProvider provider)
	{
		return 0.0;
	}

	decimal IConvertible.ToDecimal(IFormatProvider provider)
	{
		return 0m;
	}

	DateTime IConvertible.ToDateTime(IFormatProvider provider)
	{
		return default;
	}

	object IConvertible.ToType(Type type, IFormatProvider provider)
	{
		return null;
	}

	IEnumerator<char> IEnumerable<char>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	internal static int CompareOrdinalUnchecked(string strA, int indexA, int lenA, string strB, int indexB, int lenB)
	{
		return 0;
	}

	public int IndexOf(char value, int startIndex, int count)
	{
		return 0;
	}

	internal int IndexOfUnchecked(char value, int startIndex, int count)
	{
		return 0;
	}

	internal int IndexOfUnchecked(string value, int startIndex, int count)
	{
		return 0;
	}

	public int IndexOfAny(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	private int IndexOfAnyUnchecked(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	public int LastIndexOf(char value, int startIndex, int count)
	{
		return 0;
	}

	internal int LastIndexOfUnchecked(char value, int startIndex, int count)
	{
		return 0;
	}

	public int LastIndexOfAny(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	private int LastIndexOfAnyUnchecked(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	internal static int nativeCompareOrdinalEx(string strA, int indexA, string strB, int indexB, int count)
	{
		return 0;
	}

	private string ReplaceInternal(char oldChar, char newChar)
	{
		return null;
	}

	internal string ReplaceInternal(string oldValue, string newValue)
	{
		return null;
	}

	private string ReplaceUnchecked(string oldValue, string newValue)
	{
		return null;
	}

	private string ReplaceFallback(string oldValue, string newValue, int testedCount)
	{
		return null;
	}

	private string PadHelper(int totalWidth, char paddingChar, bool isRightPadded)
	{
		return null;
	}

	internal bool StartsWithOrdinalUnchecked(string value)
	{
		return false;
	}

	internal bool IsAscii()
	{
		return false;
	}

	internal unsafe static void CharCopy(char* dest, char* src, int count)
	{
	}

	private unsafe static void memset(byte* dest, int val, int len)
	{
	}

	private unsafe static void memcpy(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void bzero(byte* dest, int len)
	{
	}

	internal unsafe static void bzero_aligned_1(byte* dest, int len)
	{
	}

	internal unsafe static void bzero_aligned_2(byte* dest, int len)
	{
	}

	internal unsafe static void bzero_aligned_4(byte* dest, int len)
	{
	}

	internal unsafe static void bzero_aligned_8(byte* dest, int len)
	{
	}

	internal unsafe static void memcpy_aligned_1(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void memcpy_aligned_2(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void memcpy_aligned_4(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void memcpy_aligned_8(byte* dest, byte* src, int size)
	{
	}

	private unsafe string CreateString(sbyte* value)
	{
		return null;
	}

	private unsafe string CreateString(sbyte* value, int startIndex, int length)
	{
		return null;
	}

	private unsafe string CreateString(char* value)
	{
		return null;
	}

	private unsafe string CreateString(char* value, int startIndex, int length)
	{
		return null;
	}

	private string CreateString(char[] val, int startIndex, int length)
	{
		return null;
	}

	private string CreateString(char[] val)
	{
		return null;
	}

	private string CreateString(char c, int count)
	{
		return null;
	}

	private unsafe string CreateString(sbyte* value, int startIndex, int length, Encoding enc)
	{
		return null;
	}
}
