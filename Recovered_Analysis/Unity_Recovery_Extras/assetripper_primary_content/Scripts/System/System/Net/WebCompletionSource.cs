using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace System.Net;

internal class WebCompletionSource
{
	private enum State
	{
		Running = 0,
		Completed = 1,
		Canceled = 2,
		Faulted = 3
	}

	private class Result
	{
		public State State { get; }

		public ExceptionDispatchInfo Error { get; }

		public Result(State state, ExceptionDispatchInfo error)
		{
		}
	}

	private TaskCompletionSource<Result> completion;

	public bool IsCompleted => false;

	public bool TrySetCompleted()
	{
		return false;
	}

	public bool TrySetCanceled()
	{
		return false;
	}

	public bool TrySetException(Exception error)
	{
		return false;
	}

	public void ThrowOnError()
	{
	}

	public Task<bool> WaitForCompletion(bool throwOnError)
	{
		return null;
	}
}
