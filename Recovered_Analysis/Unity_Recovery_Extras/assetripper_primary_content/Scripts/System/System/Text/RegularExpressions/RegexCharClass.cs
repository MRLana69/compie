using System.Collections.Generic;
using System.Globalization;

namespace System.Text.RegularExpressions;

internal sealed class RegexCharClass
{
	private struct LowerCaseMapping
	{
		internal char _chMin = '\0';

		internal char _chMax = '\0';

		internal int _lcOp = 0;

		internal int _data = 0;

		internal LowerCaseMapping(char chMin, char chMax, int lcOp, int data)
		{
		}
	}

	private sealed class SingleRangeComparer : IComparer<SingleRange>
	{
		public int Compare(SingleRange x, SingleRange y)
		{
			return 0;
		}
	}

	private sealed class SingleRange
	{
		internal char _first;

		internal char _last;

		internal SingleRange(char first, char last)
		{
		}
	}

	private List<SingleRange> _rangelist;

	private StringBuilder _categories;

	private bool _canonical;

	private bool _negate;

	private RegexCharClass _subtractor;

	private static readonly string InternalRegexIgnoreCase;

	private static readonly string Space;

	private static readonly string NotSpace;

	private static readonly string Word;

	private static readonly string NotWord;

	internal static readonly string SpaceClass;

	internal static readonly string NotSpaceClass;

	internal static readonly string WordClass;

	internal static readonly string NotWordClass;

	internal static readonly string DigitClass;

	internal static readonly string NotDigitClass;

	private static Dictionary<string, string> _definedCategories;

	private static readonly string[,] _propTable;

	private static readonly LowerCaseMapping[] _lcTable;

	internal bool CanMerge => false;

	internal bool Negate
	{
		set
		{
		}
	}

	static RegexCharClass()
	{
	}

	internal RegexCharClass()
	{
	}

	private RegexCharClass(bool negate, List<SingleRange> ranges, StringBuilder categories, RegexCharClass subtraction)
	{
	}

	internal void AddChar(char c)
	{
	}

	internal void AddCharClass(RegexCharClass cc)
	{
	}

	private void AddSet(string set)
	{
	}

	internal void AddSubtraction(RegexCharClass sub)
	{
	}

	internal void AddRange(char first, char last)
	{
	}

	internal void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern)
	{
	}

	private void AddCategory(string category)
	{
	}

	internal void AddLowercase(CultureInfo culture)
	{
	}

	private void AddLowercaseRange(char chMin, char chMax, CultureInfo culture)
	{
	}

	internal void AddWord(bool ecma, bool negate)
	{
	}

	internal void AddSpace(bool ecma, bool negate)
	{
	}

	internal void AddDigit(bool ecma, bool negate, string pattern)
	{
	}

	internal static char SingletonChar(string set)
	{
		return '\0';
	}

	internal static bool IsMergeable(string charClass)
	{
		return false;
	}

	internal static bool IsEmpty(string charClass)
	{
		return false;
	}

	internal static bool IsSingleton(string set)
	{
		return false;
	}

	internal static bool IsSingletonInverse(string set)
	{
		return false;
	}

	private static bool IsSubtraction(string charClass)
	{
		return false;
	}

	internal static bool IsNegated(string set)
	{
		return false;
	}

	internal static bool IsECMAWordChar(char ch)
	{
		return false;
	}

	internal static bool IsWordChar(char ch)
	{
		return false;
	}

	internal static bool CharInClass(char ch, string set)
	{
		return false;
	}

	internal static bool CharInClassRecursive(char ch, string set, int start)
	{
		return false;
	}

	private static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength)
	{
		return false;
	}

	private static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength)
	{
		return false;
	}

	private static bool CharInCategoryGroup(char ch, UnicodeCategory chcategory, string category, ref int i)
	{
		return false;
	}

	private static string NegateCategory(string category)
	{
		return null;
	}

	internal static RegexCharClass Parse(string charClass)
	{
		return null;
	}

	private static RegexCharClass ParseRecursive(string charClass, int start)
	{
		return null;
	}

	private int RangeCount()
	{
		return 0;
	}

	internal string ToStringClass()
	{
		return null;
	}

	private SingleRange GetRangeAt(int i)
	{
		return null;
	}

	private void Canonicalize()
	{
	}

	private static string SetFromProperty(string capname, bool invert, string pattern)
	{
		return null;
	}
}
