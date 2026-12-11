namespace System.Threading;

public class CancellationTokenSource : IDisposable
{
	private static readonly CancellationTokenSource _staticSource_Set;

	private static readonly CancellationTokenSource _staticSource_NotCancelable;

	private static readonly int s_nLists;

	private ManualResetEvent m_kernelEvent;

	private SparselyPopulatedArray<CancellationCallbackInfo>[] m_registeredCallbacksLists;

	private const int CANNOT_BE_CANCELED = 0;

	private const int NOT_CANCELED = 1;

	private const int NOTIFYING = 2;

	private const int NOTIFYINGCOMPLETE = 3;

	private int m_state;

	private int m_threadIDExecutingCallbacks;

	private bool m_disposed;

	private CancellationTokenRegistration[] m_linkingRegistrations;

	private static readonly Action<object> s_LinkedTokenCancelDelegate;

	private CancellationCallbackInfo m_executingCallback;

	private Timer m_timer;

	private static readonly TimerCallback s_timerCallback;

	public bool IsCancellationRequested => false;

	internal bool IsCancellationCompleted => false;

	internal bool IsDisposed => false;

	internal int ThreadIDExecutingCallbacks
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public CancellationToken Token => default;

	internal bool CanBeCanceled => false;

	internal CancellationCallbackInfo ExecutingCallback => null;

	private static void LinkedTokenCancelDelegate(object source)
	{
	}

	public CancellationTokenSource()
	{
	}

	private CancellationTokenSource(bool set)
	{
	}

	public void Cancel()
	{
	}

	public void Cancel(bool throwOnFirstException)
	{
	}

	public void CancelAfter(TimeSpan delay)
	{
	}

	public void CancelAfter(int millisecondsDelay)
	{
	}

	private static void TimerCallbackLogic(object obj)
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	internal void ThrowIfDisposed()
	{
	}

	private static void ThrowObjectDisposedException()
	{
	}

	internal static CancellationTokenSource InternalGetStaticSource(bool set)
	{
		return null;
	}

	internal CancellationTokenRegistration InternalRegister(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext executionContext)
	{
		return default;
	}

	private void NotifyCancellation(bool throwOnFirstException)
	{
	}

	private void ExecuteCallbackHandlers(bool throwOnFirstException)
	{
	}

	private void CancellationCallbackCoreWork_OnSyncContext(object obj)
	{
	}

	private void CancellationCallbackCoreWork(CancellationCallbackCoreWorkArguments args)
	{
	}

	public static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token1, CancellationToken token2)
	{
		return null;
	}

	public static CancellationTokenSource CreateLinkedTokenSource(params CancellationToken[] tokens)
	{
		return null;
	}

	internal void WaitForCallbackToComplete(CancellationCallbackInfo callbackInfo)
	{
	}
}
