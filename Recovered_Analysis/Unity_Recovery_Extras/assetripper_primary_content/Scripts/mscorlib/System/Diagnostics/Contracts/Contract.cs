using System.Collections.Generic;

namespace System.Diagnostics.Contracts;

public static class Contract
{
	public static bool ForAll<T>(IEnumerable<T> collection, Predicate<T> predicate)
	{
		return false;
	}
}
