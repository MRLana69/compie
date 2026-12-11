namespace System.Threading.Tasks;

internal sealed class SynchronizationContextTaskScheduler : TaskScheduler
{
	private SynchronizationContext m_synchronizationContext;

	private static SendOrPostCallback s_postCallback;

	internal SynchronizationContextTaskScheduler()
	{
	}

	protected internal override void QueueTask(Task task)
	{
	}

	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
	{
		return false;
	}

	private static void PostCallback(object obj)
	{
	}
}
