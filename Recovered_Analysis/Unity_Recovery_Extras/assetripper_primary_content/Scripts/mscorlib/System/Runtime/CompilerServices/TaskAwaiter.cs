using System.Threading.Tasks;

namespace System.Runtime.CompilerServices;

public struct TaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
{
	private readonly Task m_task = null;

	public bool IsCompleted => false;

	internal TaskAwaiter(Task task)
	{
	}

	public void OnCompleted(Action continuation)
	{
	}

	public void UnsafeOnCompleted(Action continuation)
	{
	}

	public void GetResult()
	{
	}

	internal static void ValidateEnd(Task task)
	{
	}

	private static void HandleNonSuccessAndDebuggerNotification(Task task)
	{
	}

	private static void ThrowForNonSuccess(Task task)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext)
	{
	}
}
public struct TaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion
{
	private readonly Task<TResult> m_task = null;

	public bool IsCompleted => false;

	internal TaskAwaiter(Task<TResult> task)
	{
	}

	public void OnCompleted(Action continuation)
	{
	}

	public void UnsafeOnCompleted(Action continuation)
	{
	}

	public TResult GetResult()
	{
		return default;
	}
}
