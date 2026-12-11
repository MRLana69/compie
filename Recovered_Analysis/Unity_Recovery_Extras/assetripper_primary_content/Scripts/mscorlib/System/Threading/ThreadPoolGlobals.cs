namespace System.Threading;

internal static class ThreadPoolGlobals
{
	public static uint tpQuantum;

	public static int processorCount;

	public static bool tpHosted;

	public static bool vmTpInitialized;

	public static bool enableWorkerTracking;

	public static ThreadPoolWorkQueue workQueue;

	static ThreadPoolGlobals()
	{
	}
}
