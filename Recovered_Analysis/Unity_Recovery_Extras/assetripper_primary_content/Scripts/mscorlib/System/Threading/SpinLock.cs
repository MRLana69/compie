namespace System.Threading;

public struct SpinLock(bool enableThreadOwnerTracking)
{
	internal class SystemThreading_SpinLockDebugView
	{
	}

	private int m_owner = 0;

	private static int MAXIMUM_WAITERS;

	public bool IsHeldByCurrentThread => false;

	public bool IsThreadOwnerTrackingEnabled => false;

	public void Enter(ref bool lockTaken)
	{
	}

	public void TryEnter(int millisecondsTimeout, ref bool lockTaken)
	{
	}

	private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken)
	{
	}

	private void DecrementWaiters()
	{
	}

	private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken)
	{
	}

	public void Exit(bool useMemoryBarrier)
	{
	}

	private void ExitSlowPath(bool useMemoryBarrier)
	{
	}
}
