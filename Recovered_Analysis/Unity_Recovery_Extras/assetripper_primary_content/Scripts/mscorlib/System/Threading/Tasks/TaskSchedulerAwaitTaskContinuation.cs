namespace System.Threading.Tasks;

internal sealed class TaskSchedulerAwaitTaskContinuation : AwaitTaskContinuation
{
	private readonly TaskScheduler m_scheduler;

	internal unsafe TaskSchedulerAwaitTaskContinuation(TaskScheduler scheduler, Action action, bool flowExecutionContext, ref StackCrawlMark stackMark)
		: base(null, flowExecutionContext: false, ref *(StackCrawlMark*)null)
	{
	}

	internal sealed override void Run(Task ignored, bool canInlineContinuationTask)
	{
	}
}
