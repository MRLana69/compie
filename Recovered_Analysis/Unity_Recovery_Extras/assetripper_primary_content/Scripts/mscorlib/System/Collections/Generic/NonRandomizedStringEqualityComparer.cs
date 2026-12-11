namespace System.Collections.Generic;

[Serializable]
internal sealed class NonRandomizedStringEqualityComparer : EqualityComparer<string>
{
	public sealed override bool Equals(string x, string y)
	{
		return false;
	}

	public sealed override int GetHashCode(string obj)
	{
		return 0;
	}
}
