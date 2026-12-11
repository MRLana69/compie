using System.Runtime.CompilerServices;

namespace System.Threading;

public static class ThreadPool
{
	private static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, TimeSpan timeout, bool executeOnlyOnce)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool QueueUserWorkItem(WaitCallback callBack, object state)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool QueueUserWorkItem(WaitCallback callBack)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool UnsafeQueueUserWorkItem(WaitCallback callBack, object state)
	{
		return false;
	}

	private static bool QueueUserWorkItemHelper(WaitCallback callBack, object state, ref StackCrawlMark stackMark, bool compressStack)
	{
		return false;
	}

	internal static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal)
	{
	}

	internal static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem)
	{
		return false;
	}

	internal static bool RequestWorkerThread()
	{
		return false;
	}

	private static void EnsureVMInitialized()
	{
	}

	internal static bool NotifyWorkItemComplete()
	{
		return false;
	}

	internal static void ReportThreadStatus(bool isWorking)
	{
	}

	internal static void NotifyWorkItemProgress()
	{
	}

	internal static void NotifyWorkItemProgressNative()
	{
	}

	internal static bool IsThreadPoolHosted()
	{
		return false;
	}

	private static void InitializeVMTp(ref bool enableWorkerTracking)
	{
	}
}
