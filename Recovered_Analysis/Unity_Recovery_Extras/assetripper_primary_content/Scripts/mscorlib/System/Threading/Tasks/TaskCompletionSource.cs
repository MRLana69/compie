namespace System.Threading.Tasks;

public class TaskCompletionSource<TResult>
{
	private readonly Task<TResult> m_task;

	public Task<TResult> Task => null;

	public TaskCompletionSource()
	{
	}

	public TaskCompletionSource(TaskCreationOptions creationOptions)
	{
	}

	public TaskCompletionSource(object state, TaskCreationOptions creationOptions)
	{
	}

	private void SpinUntilCompleted()
	{
	}

	public bool TrySetException(Exception exception)
	{
		return false;
	}

	public void SetException(Exception exception)
	{
	}

	public bool TrySetResult(TResult result)
	{
		return false;
	}

	public void SetResult(TResult result)
	{
	}

	public bool TrySetCanceled()
	{
		return false;
	}

	public bool TrySetCanceled(CancellationToken cancellationToken)
	{
		return false;
	}

	public void SetCanceled()
	{
	}
}
