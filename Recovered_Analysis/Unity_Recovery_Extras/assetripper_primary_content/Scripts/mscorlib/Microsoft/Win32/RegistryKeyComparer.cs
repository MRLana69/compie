using System.Collections;

namespace Microsoft.Win32;

internal class RegistryKeyComparer : IEqualityComparer
{
	public new bool Equals(object x, object y)
	{
		return false;
	}

	public int GetHashCode(object obj)
	{
		return 0;
	}
}
