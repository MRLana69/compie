using System.Threading.Tasks;

namespace System.Threading;

public class SemaphoreSlim : IDisposable
{
	private sealed class TaskNode : Task<bool>, IThreadPoolWorkItem
	{
		internal TaskNode Prev;

		internal TaskNode Next;

		internal TaskNode()
		{
		}

		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
		}

		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}
	}

	private int m_currentCount;

	private readonly int m_maxCount;

	private int m_waitCount;

	private object m_lockObj;

	private ManualResetEvent m_waitHandle;

	private TaskNode m_asyncHead;

	private TaskNode m_asyncTail;

	private static readonly Task<bool> s_trueTask;

	private const int NO_MAXIMUM = int.MaxValue;

	private static Action<object> s_cancellationTokenCanceledEventHandler;

	public SemaphoreSlim(int initialCount, int maxCount)
	{
	}

	public void Wait()
	{
	}

	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
	{
		return false;
	}

	private bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken)
	{
		return false;
	}

	public Task WaitAsync()
	{
		return null;
	}

	public Task WaitAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public Task<bool> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken)
	{
		return null;
	}

	private TaskNode CreateAndAddAsyncWaiter()
	{
		return null;
	}

	private bool RemoveAsyncWaiter(TaskNode task)
	{
		return false;
	}

	private Task<bool> WaitUntilCountOrTimeoutAsync(TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken)
	{
		return null;
	}

	public int Release()
	{
		return 0;
	}

	public int Release(int releaseCount)
	{
		return 0;
	}

	private static void QueueWaiterTask(TaskNode waiterTask)
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	private static void CancellationTokenCanceledEventHandler(object obj)
	{
	}

	private void CheckDispose()
	{
	}

	private static string GetResourceString(string str)
	{
		return null;
	}
}
