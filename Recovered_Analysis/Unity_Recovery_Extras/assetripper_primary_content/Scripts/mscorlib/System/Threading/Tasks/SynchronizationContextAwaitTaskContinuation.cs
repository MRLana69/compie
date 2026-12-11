using System.Runtime.CompilerServices;

namespace System.Threading.Tasks;

internal sealed class SynchronizationContextAwaitTaskContinuation : AwaitTaskContinuation
{
	private static readonly SendOrPostCallback s_postCallback;

	private static ContextCallback s_postActionCallback;

	private readonly SynchronizationContext m_syncContext;

	internal unsafe SynchronizationContextAwaitTaskContinuation(SynchronizationContext context, Action action, bool flowExecutionContext, ref StackCrawlMark stackMark)
		: base(null, flowExecutionContext: false, ref *(StackCrawlMark*)null)
	{
	}

	internal sealed override void Run(Task task, bool canInlineContinuationTask)
	{
	}

	private static void PostAction(object state)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static ContextCallback GetPostActionCallback()
	{
		return null;
	}
}
