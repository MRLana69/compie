namespace System.Threading;

internal class CancellationCallbackInfo
{
	internal readonly Action<object> Callback;

	internal readonly object StateForCallback;

	internal readonly SynchronizationContext TargetSyncContext;

	internal readonly ExecutionContext TargetExecutionContext;

	internal readonly CancellationTokenSource CancellationTokenSource;

	private static ContextCallback s_executionContextCallback;

	internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource)
	{
	}

	internal void ExecuteCallback()
	{
	}

	private static void ExecutionContextCallback(object obj)
	{
	}
}
