namespace System.Collections;

[Serializable]
internal class CompatibleComparer : IEqualityComparer
{
	private IComparer _comparer;

	private IHashCodeProvider _hcp;

	internal IComparer Comparer => null;

	internal IHashCodeProvider HashCodeProvider => null;

	internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
	{
	}

	public int Compare(object a, object b)
	{
		return 0;
	}

	public new bool Equals(object a, object b)
	{
		return false;
	}

	public int GetHashCode(object obj)
	{
		return 0;
	}
}
