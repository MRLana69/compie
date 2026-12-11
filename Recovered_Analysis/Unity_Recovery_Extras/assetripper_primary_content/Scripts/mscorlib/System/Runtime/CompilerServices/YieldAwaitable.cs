using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.CompilerServices;

[StructLayout((LayoutKind)0, Size = 1)]
public struct YieldAwaitable
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public struct YieldAwaiter : ICriticalNotifyCompletion, INotifyCompletion
	{
		private static readonly WaitCallback s_waitCallbackRunAction;

		private static readonly SendOrPostCallback s_sendOrPostCallbackRunAction;

		public bool IsCompleted => false;

		public void OnCompleted(Action continuation)
		{
		}

		public void UnsafeOnCompleted(Action continuation)
		{
		}

		private static void QueueContinuation(Action continuation, bool flowContext)
		{
		}

		private static void RunAction(object state)
		{
		}

		public void GetResult()
		{
		}
	}

	public YieldAwaiter GetAwaiter()
	{
		return default;
	}
}
