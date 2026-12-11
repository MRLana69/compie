using System.Diagnostics.Tracing;

namespace System.Collections.Concurrent;

internal sealed class CDSCollectionETWBCLProvider : EventSource
{
	public static CDSCollectionETWBCLProvider Log;

	private CDSCollectionETWBCLProvider()
	{
	}

	public void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets)
	{
	}
}
