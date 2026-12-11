using System.Runtime.Serialization;

namespace System.Globalization;

[Serializable]
public class TextInfo : ICloneable, IDeserializationCallback
{
	[OptionalField]
	private string m_listSeparator;

	[OptionalField]
	private bool m_isReadOnly;

	[OptionalField]
	private string m_cultureName;

	[NonSerialized]
	private CultureData m_cultureData;

	[NonSerialized]
	private string m_textInfoName;

	[NonSerialized]
	private bool? m_IsAsciiCasingSameAsInvariant;

	internal static TextInfo s_Invariant;

	[OptionalField]
	private string customCultureName;

	[OptionalField]
	internal int m_nDataItem;

	[OptionalField]
	internal bool m_useUserOverride;

	[OptionalField]
	internal int m_win32LangID;

	private const int wordSeparatorMask = 536672256;

	internal static TextInfo Invariant => null;

	public string CultureName => null;

	private bool IsAsciiCasingSameAsInvariant => false;

	internal TextInfo(CultureData cultureData)
	{
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx)
	{
	}

	private void OnDeserialized()
	{
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx)
	{
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx)
	{
	}

	internal static int GetHashCodeOrdinalIgnoreCase(string s)
	{
		return 0;
	}

	internal static int GetHashCodeOrdinalIgnoreCase(string s, bool forceRandomizedHashing, long additionalEntropy)
	{
		return 0;
	}

	internal static int CompareOrdinalIgnoreCase(string str1, string str2)
	{
		return 0;
	}

	internal static int CompareOrdinalIgnoreCaseEx(string strA, int indexA, string strB, int indexB, int lengthA, int lengthB)
	{
		return 0;
	}

	internal static int IndexOfStringOrdinalIgnoreCase(string source, string value, int startIndex, int count)
	{
		return 0;
	}

	internal static int LastIndexOfStringOrdinalIgnoreCase(string source, string value, int startIndex, int count)
	{
		return 0;
	}

	public virtual object Clone()
	{
		return null;
	}

	internal void SetReadOnlyState(bool readOnly)
	{
	}

	public virtual char ToLower(char c)
	{
		return '\0';
	}

	public virtual string ToLower(string str)
	{
		return null;
	}

	private static char ToLowerAsciiInvariant(char c)
	{
		return '\0';
	}

	public virtual char ToUpper(char c)
	{
		return '\0';
	}

	public virtual string ToUpper(string str)
	{
		return null;
	}

	private static char ToUpperAsciiInvariant(char c)
	{
		return '\0';
	}

	private static bool IsAscii(char c)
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

	public override string ToString()
	{
		return null;
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	internal int GetCaseInsensitiveHashCode(string str)
	{
		return 0;
	}

	internal int GetCaseInsensitiveHashCode(string str, bool forceRandomizedHashing, long additionalEntropy)
	{
		return 0;
	}

	private int GetInvariantCaseInsensitiveHashCode(string str)
	{
		return 0;
	}

	private string ToUpperInternal(string str)
	{
		return null;
	}

	private string ToLowerInternal(string str)
	{
		return null;
	}

	private char ToUpperInternal(char c)
	{
		return '\0';
	}

	private char ToLowerInternal(char c)
	{
		return '\0';
	}

	private static int InternalCompareStringOrdinalIgnoreCase(string strA, int indexA, string strB, int indexB, int lenA, int lenB)
	{
		return 0;
	}

	internal TextInfo()
	{
	}
}
