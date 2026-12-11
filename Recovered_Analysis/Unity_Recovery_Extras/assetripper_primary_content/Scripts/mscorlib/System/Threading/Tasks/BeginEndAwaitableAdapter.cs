using System.Runtime.CompilerServices;

namespace System.Threading.Tasks;

internal sealed class BeginEndAwaitableAdapter : ICriticalNotifyCompletion, INotifyCompletion
{
	private static readonly Action CALLBACK_RAN;

	private IAsyncResult _asyncResult;

	private Action _continuation;

	public static readonly AsyncCallback Callback;

	public bool IsCompleted => false;

	public BeginEndAwaitableAdapter GetAwaiter()
	{
		return null;
	}

	public void UnsafeOnCompleted(Action continuation)
	{
	}

	public void OnCompleted(Action continuation)
	{
	}

	public IAsyncResult GetResult()
	{
		return null;
	}
}
