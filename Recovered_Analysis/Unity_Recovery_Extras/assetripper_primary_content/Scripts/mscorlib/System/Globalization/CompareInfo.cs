using System.Collections.Generic;
using System.Runtime.Serialization;
using Mono.Globalization.Unicode;

namespace System.Globalization;

[Serializable]
public class CompareInfo : IDeserializationCallback
{
	private const CompareOptions ValidIndexMaskOffFlags = ~(CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreSymbols | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);

	private const CompareOptions ValidCompareMaskOffFlags = ~(CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreSymbols | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth | CompareOptions.StringSort);

	private const CompareOptions ValidHashCodeOfStringMaskOffFlags = ~(CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreSymbols | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);

	[OptionalField]
	private string m_name;

	[NonSerialized]
	private string m_sortName;

	[OptionalField]
	private int win32LCID;

	private int culture;

	private const int LINGUISTIC_IGNORECASE = 16;

	private const int NORM_IGNORECASE = 1;

	private const int NORM_IGNOREKANATYPE = 65536;

	private const int LINGUISTIC_IGNOREDIACRITIC = 32;

	private const int NORM_IGNORENONSPACE = 2;

	private const int NORM_IGNORESYMBOLS = 4;

	private const int NORM_IGNOREWIDTH = 131072;

	private const int SORT_STRINGSORT = 4096;

	private const int COMPARE_OPTIONS_ORDINAL = 1073741824;

	internal const int NORM_LINGUISTIC_CASING = 134217728;

	private const int RESERVED_FIND_ASCII_STRING = 536870912;

	private const int SORT_VERSION_WHIDBEY = 4096;

	private const int SORT_VERSION_V4 = 393473;

	[OptionalField]
	private SortVersion m_SortVersion;

	[NonSerialized]
	private SimpleCollator collator;

	private static Dictionary<string, SimpleCollator> collators;

	private static bool managedCollation;

	private static bool managedCollationChecked;

	public virtual string Name => null;

	private static bool UseManagedCollation => false;

	internal CompareInfo(CultureInfo culture)
	{
	}

	public static CompareInfo GetCompareInfo(string name)
	{
		return null;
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

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	public virtual int Compare(string string1, string string2)
	{
		return 0;
	}

	public virtual int Compare(string string1, string string2, CompareOptions options)
	{
		return 0;
	}

	public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	private static int CompareOrdinal(string string1, int offset1, int length1, string string2, int offset2, int length2)
	{
		return 0;
	}

	public virtual bool IsPrefix(string source, string prefix, CompareOptions options)
	{
		return false;
	}

	public virtual bool IsSuffix(string source, string suffix, CompareOptions options)
	{
		return false;
	}

	public virtual int IndexOf(string source, string value, CompareOptions options)
	{
		return 0;
	}

	public virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options)
	{
		return 0;
	}

	public virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options)
	{
		return 0;
	}

	public virtual SortKey GetSortKey(string source, CompareOptions options)
	{
		return null;
	}

	private SortKey CreateSortKey(string source, CompareOptions options)
	{
		return null;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal int GetHashCodeOfString(string source, CompareOptions options)
	{
		return 0;
	}

	internal int GetHashCodeOfString(string source, CompareOptions options, bool forceRandomizedHashing, long additionalEntropy)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	private SimpleCollator GetCollator()
	{
		return null;
	}

	private SortKey CreateSortKeyCore(string source, CompareOptions options)
	{
		return null;
	}

	private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
	{
		return 0;
	}

	private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
	{
		return 0;
	}

	private void assign_sortkey(object key, string source, CompareOptions options)
	{
	}

	private int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	private int internal_index(string source, int sindex, int count, string value, CompareOptions options, bool first)
	{
		return 0;
	}

	internal CompareInfo()
	{
	}
}
