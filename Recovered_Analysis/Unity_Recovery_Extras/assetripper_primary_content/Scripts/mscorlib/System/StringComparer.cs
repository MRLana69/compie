using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System;

[Serializable]
public abstract class StringComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string>
{
	private static readonly StringComparer _invariantCulture;

	private static readonly StringComparer _invariantCultureIgnoreCase;

	private static readonly StringComparer _ordinal;

	private static readonly StringComparer _ordinalIgnoreCase;

	public static StringComparer InvariantCulture => null;

	public static StringComparer InvariantCultureIgnoreCase => null;

	public static StringComparer CurrentCultureIgnoreCase => null;

	public static StringComparer Ordinal => null;

	public static StringComparer OrdinalIgnoreCase => null;

	public static StringComparer Create(CultureInfo culture, bool ignoreCase)
	{
		return null;
	}

	public int Compare(object x, object y)
	{
		return 0;
	}

	public new bool Equals(object x, object y)
	{
		return false;
	}

	public int GetHashCode(object obj)
	{
		return 0;
	}

	public abstract int Compare(string x, string y);

	public abstract bool Equals(string x, string y);

	public abstract int GetHashCode(string obj);
}
