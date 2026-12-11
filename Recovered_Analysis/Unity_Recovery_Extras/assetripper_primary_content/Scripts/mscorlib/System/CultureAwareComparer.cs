using System.Globalization;
using System.Runtime.Serialization;

namespace System;

[Serializable]
internal sealed class CultureAwareComparer : StringComparer
{
	private CompareInfo _compareInfo;

	private bool _ignoreCase;

	[OptionalField]
	private CompareOptions _options;

	internal CultureAwareComparer(CultureInfo culture, bool ignoreCase)
	{
	}

	public override int Compare(string x, string y)
	{
		return 0;
	}

	public override bool Equals(string x, string y)
	{
		return false;
	}

	public override int GetHashCode(string obj)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
