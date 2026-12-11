using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace System.Threading.Tasks;

public class Task<TResult> : Task
{
	internal TResult m_result;

	private static readonly TaskFactory<TResult> s_Factory;

	internal static readonly Func<Task<Task>, Task<TResult>> TaskWhenAnyCast;

	public TResult Result => default;

	internal TResult ResultOnSuccess => default;

	public new static TaskFactory<TResult> Factory => null;

	internal Task()
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(object state, TaskCreationOptions options)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(TResult result)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(bool canceled, TResult result, TaskCreationOptions creationOptions, CancellationToken ct)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(Func<object, TResult> valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal Task(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal static Task<TResult> StartNew(Task parent, Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
	{
		return null;
	}

	internal static Task<TResult> StartNew(Task parent, Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
	{
		return null;
	}

	internal bool TrySetResult(TResult result)
	{
		return false;
	}

	internal void DangerousSetResult(TResult result)
	{
	}

	internal TResult GetResultCore(bool waitCompletionNotification)
	{
		return default;
	}

	internal bool TrySetException(object exceptionObject)
	{
		return false;
	}

	internal bool TrySetCanceled(CancellationToken tokenToRecord)
	{
		return false;
	}

	internal bool TrySetCanceled(CancellationToken tokenToRecord, object cancellationException)
	{
		return false;
	}

	internal override void InnerInvoke()
	{
	}

	public new TaskAwaiter<TResult> GetAwaiter()
	{
		return default;
	}

	public new ConfiguredTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task ContinueWith(Action<Task<TResult>> continuationAction)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task ContinueWith(Action<Task<TResult>> continuationAction, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
	{
		return null;
	}

	internal Task ContinueWith(Action<Task<TResult>> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskContinuationOptions continuationOptions)
	{
		return null;
	}

	internal Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
	{
		return null;
	}
}
public class Task : IThreadPoolWorkItem, IAsyncResult, IDisposable
{
	internal class ContingentProperties
	{
		internal ExecutionContext m_capturedContext;

		internal ManualResetEventSlim m_completionEvent;

		internal TaskExceptionHolder m_exceptionsHolder;

		internal CancellationToken m_cancellationToken;

		internal Shared<CancellationTokenRegistration> m_cancellationRegistration;

		internal int m_internalCancellationRequested;

		internal int m_completionCountdown;

		internal List<Task> m_exceptionalChildren;

		internal void SetCompleted()
		{
		}

		internal void DeregisterCancellationCallback()
		{
		}
	}

	private sealed class SetOnInvokeMres : ManualResetEventSlim, ITaskCompletionAction
	{
		internal SetOnInvokeMres()
			: base(initialState: false)
		{
		}

		public void Invoke(Task completingTask)
		{
		}
	}

	private sealed class DelayPromise : Task<VoidTaskResult>
	{
		internal readonly CancellationToken Token;

		internal CancellationTokenRegistration Registration;

		internal Timer Timer;

		internal DelayPromise(CancellationToken token)
		{
		}

		internal void Complete()
		{
		}
	}

	private sealed class WhenAllPromise : Task<VoidTaskResult>, ITaskCompletionAction
	{
		private readonly Task[] m_tasks;

		private int m_count;

		internal override bool ShouldNotifyDebuggerOfWaitCompletion => false;

		internal WhenAllPromise(Task[] tasks)
		{
		}

		public void Invoke(Task completedTask)
		{
		}
	}

	private sealed class WhenAllPromise<T> : Task<T[]>, ITaskCompletionAction
	{
		private readonly Task<T>[] m_tasks;

		private int m_count;

		internal override bool ShouldNotifyDebuggerOfWaitCompletion => false;

		internal WhenAllPromise(Task<T>[] tasks)
		{
		}

		public void Invoke(Task ignored)
		{
		}
	}

	[ThreadStatic]
	internal static Task t_currentTask;

	[ThreadStatic]
	private static StackGuard t_stackGuard;

	internal static int s_taskIdCounter;

	private static readonly TaskFactory s_factory;

	private int m_taskId;

	internal object m_action;

	internal object m_stateObject;

	internal TaskScheduler m_taskScheduler;

	internal readonly Task m_parent;

	internal int m_stateFlags;

	private const int OptionsMask = 65535;

	internal const int TASK_STATE_STARTED = 65536;

	internal const int TASK_STATE_DELEGATE_INVOKED = 131072;

	internal const int TASK_STATE_DISPOSED = 262144;

	internal const int TASK_STATE_EXCEPTIONOBSERVEDBYPARENT = 524288;

	internal const int TASK_STATE_CANCELLATIONACKNOWLEDGED = 1048576;

	internal const int TASK_STATE_FAULTED = 2097152;

	internal const int TASK_STATE_CANCELED = 4194304;

	internal const int TASK_STATE_WAITING_ON_CHILDREN = 8388608;

	internal const int TASK_STATE_RAN_TO_COMPLETION = 16777216;

	internal const int TASK_STATE_WAITINGFORACTIVATION = 33554432;

	internal const int TASK_STATE_COMPLETION_RESERVED = 67108864;

	internal const int TASK_STATE_THREAD_WAS_ABORTED = 134217728;

	internal const int TASK_STATE_WAIT_COMPLETION_NOTIFICATION = 268435456;

	internal const int TASK_STATE_EXECUTIONCONTEXT_IS_NULL = 536870912;

	internal const int TASK_STATE_TASKSCHEDULED_WAS_FIRED = 1073741824;

	private const int TASK_STATE_COMPLETED_MASK = 23068672;

	private const int CANCELLATION_REQUESTED = 1;

	private object m_continuationObject;

	private static readonly object s_taskCompletionSentinel;

	[FriendAccessAllowed]
	internal static bool s_asyncDebuggingEnabled;

	private static readonly Dictionary<int, Task> s_currentActiveTasks;

	private static readonly object s_activeTasksLock;

	internal ContingentProperties m_contingentProperties;

	private static readonly Action<object> s_taskCancelCallback;

	private static readonly Func<ContingentProperties> s_createContingentProperties;

	private static Task s_completedTask;

	private static readonly Predicate<Task> s_IsExceptionObservedByParentPredicate;

	private static ContextCallback s_ecCallback;

	private static readonly Predicate<object> s_IsTaskContinuationNullPredicate;

	internal TaskCreationOptions Options => TaskCreationOptions.None;

	internal bool IsWaitNotificationEnabledOrNotRanToCompletion
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	internal virtual bool ShouldNotifyDebuggerOfWaitCompletion => false;

	internal bool IsWaitNotificationEnabled => false;

	public int Id => 0;

	internal static Task InternalCurrent => null;

	internal static StackGuard CurrentStackGuard => null;

	public AggregateException Exception => null;

	public TaskStatus Status => TaskStatus.Created;

	public bool IsCanceled => false;

	internal bool IsCancellationRequested => false;

	internal CancellationToken CancellationToken => default;

	internal bool IsCancellationAcknowledged => false;

	public bool IsCompleted => false;

	internal bool IsRanToCompletion => false;

	public TaskCreationOptions CreationOptions => TaskCreationOptions.None;

	WaitHandle IAsyncResult.AsyncWaitHandle => null;

	public object AsyncState => null;

	bool IAsyncResult.CompletedSynchronously => false;

	internal TaskScheduler ExecutingTaskScheduler => null;

	public static TaskFactory Factory => null;

	public static Task CompletedTask => null;

	internal ManualResetEventSlim CompletedEvent => null;

	internal bool IsSelfReplicatingRoot => false;

	internal bool IsChildReplica => false;

	internal bool ExceptionRecorded => false;

	public bool IsFaulted => false;

	internal ExecutionContext CapturedContext
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool IsExceptionObservedByParent => false;

	internal bool IsDelegateInvoked => false;

	internal virtual object SavedStateForNextReplica => null;

	internal virtual object SavedStateFromPreviousReplica
	{
		set
		{
		}
	}

	internal virtual Task HandedOverChildReplica
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[FriendAccessAllowed]
	internal static bool AddToActiveTasks(Task task)
	{
		return false;
	}

	[FriendAccessAllowed]
	internal static void RemoveFromActiveTasks(int taskId)
	{
	}

	internal Task(bool canceled, TaskCreationOptions creationOptions, CancellationToken ct)
	{
	}

	internal Task()
	{
	}

	internal Task(object state, TaskCreationOptions creationOptions, bool promiseStyle)
	{
	}

	internal Task(Delegate action, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
	{
	}

	internal void TaskConstructorCore(object action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
	{
	}

	private void AssignCancellationToken(CancellationToken cancellationToken, Task antecedent, TaskContinuation continuation)
	{
	}

	private static void TaskCancelCallback(object o)
	{
	}

	internal void PossiblyCaptureContext(ref StackCrawlMark stackMark)
	{
	}

	internal static TaskCreationOptions OptionsMethod(int flags)
	{
		return TaskCreationOptions.None;
	}

	internal bool AtomicStateUpdate(int newBits, int illegalBits)
	{
		return false;
	}

	internal bool AtomicStateUpdate(int newBits, int illegalBits, ref int oldFlags)
	{
		return false;
	}

	internal void SetNotificationForWaitCompletion(bool enabled)
	{
	}

	internal bool NotifyDebuggerOfWaitCompletionIfNecessary()
	{
		return false;
	}

	internal static bool AnyTaskRequiresNotifyDebuggerOfWaitCompletion(Task[] tasks)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void NotifyDebuggerOfWaitCompletion()
	{
	}

	internal bool MarkStarted()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool FireTaskScheduledIfNeeded(TaskScheduler ts)
	{
		return false;
	}

	internal void AddNewChild()
	{
	}

	internal void DisregardChild()
	{
	}

	internal static Task InternalStartNew(Task creatingTask, Delegate action, object state, CancellationToken cancellationToken, TaskScheduler scheduler, TaskCreationOptions options, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark)
	{
		return null;
	}

	internal static int NewId()
	{
		return 0;
	}

	internal static Task InternalCurrentIfAttached(TaskCreationOptions creationOptions)
	{
		return null;
	}

	internal ContingentProperties EnsureContingentPropertiesInitialized(bool needsProtection)
	{
		return null;
	}

	private ContingentProperties EnsureContingentPropertiesInitializedCore(bool needsProtection)
	{
		return null;
	}

	private static bool IsCompletedMethod(int flags)
	{
		return false;
	}

	private static ExecutionContext CopyExecutionContext(ExecutionContext capturedContext)
	{
		return null;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	internal void ScheduleAndStart(bool needsProtection)
	{
	}

	internal void AddException(object exceptionObject)
	{
	}

	internal void AddException(object exceptionObject, bool representsCancellation)
	{
	}

	private AggregateException GetExceptions(bool includeTaskCanceledExceptions)
	{
		return null;
	}

	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
	{
		return null;
	}

	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
	{
		return null;
	}

	internal void ThrowIfExceptional(bool includeTaskCanceledExceptions)
	{
	}

	internal void UpdateExceptionObservedStatus()
	{
	}

	internal void Finish(bool bUserDelegateExecuted)
	{
	}

	internal void FinishStageTwo()
	{
	}

	internal void FinishStageThree()
	{
	}

	internal void ProcessChildCompletion(Task childTask)
	{
	}

	internal void AddExceptionsFromChildren()
	{
	}

	internal void FinishThreadAbortedTask(bool bTAEAddedToExceptionHolder, bool delegateRan)
	{
	}

	private void Execute()
	{
	}

	internal virtual bool ShouldReplicate()
	{
		return false;
	}

	internal virtual Task CreateReplicaTask(Action<object> taskReplicaDelegate, object stateObject, Task parentTask, TaskScheduler taskScheduler, TaskCreationOptions creationOptionsForReplica, InternalTaskOptions internalOptionsForReplica)
	{
		return null;
	}

	private static void ExecuteSelfReplicating(Task root)
	{
	}

	void IThreadPoolWorkItem.ExecuteWorkItem()
	{
	}

	void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
	{
	}

	internal bool ExecuteEntry(bool bPreventDoubleExecution)
	{
		return false;
	}

	private void ExecuteWithThreadLocal(ref Task currentTaskSlot)
	{
	}

	private static void ExecutionContextCallback(object obj)
	{
	}

	internal virtual void InnerInvoke()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	internal void InnerInvokeWithArg(Task childTask)
	{
	}

	private void HandleException(Exception unhandledException)
	{
	}

	public TaskAwaiter GetAwaiter()
	{
		return default;
	}

	public ConfiguredTaskAwaitable ConfigureAwait(bool continueOnCapturedContext)
	{
		return default;
	}

	internal void SetContinuationForAwait(Action continuationAction, bool continueOnCapturedContext, bool flowExecutionContext, ref StackCrawlMark stackMark)
	{
	}

	public static YieldAwaitable Yield()
	{
		return default;
	}

	public void Wait()
	{
	}

	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
	{
		return false;
	}

	private bool WrappedTryRunInline()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoOptimization)]
	internal bool InternalWait(int millisecondsTimeout, CancellationToken cancellationToken)
	{
		return false;
	}

	private bool SpinThenBlockingWait(int millisecondsTimeout, CancellationToken cancellationToken)
	{
		return false;
	}

	private bool SpinWait(int millisecondsTimeout)
	{
		return false;
	}

	internal bool InternalCancel(bool bCancelNonExecutingOnly)
	{
		return false;
	}

	internal void RecordInternalCancellationRequest()
	{
	}

	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord)
	{
	}

	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord, object cancellationException)
	{
	}

	internal void CancellationCleanupLogic()
	{
	}

	private void SetCancellationAcknowledged()
	{
	}

	internal void FinishContinuations()
	{
	}

	private void LogFinishCompletionNotification()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task ContinueWith(Action<Task> continuationAction)
	{
		return null;
	}

	private Task ContinueWith(Action<Task> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task ContinueWith(Action<Task, object> continuationAction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
	{
		return null;
	}

	private Task ContinueWith(Action<Task, object> continuationAction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction)
	{
		return null;
	}

	private Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
	{
		return null;
	}

	internal static void CreationOptionsFromContinuationOptions(TaskContinuationOptions continuationOptions, out TaskCreationOptions creationOptions, out InternalTaskOptions internalOptions)
	{
		creationOptions = default;
		internalOptions = default;
	}

	internal void ContinueWithCore(Task continuationTask, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions options)
	{
	}

	internal void AddCompletionAction(ITaskCompletionAction action)
	{
	}

	private void AddCompletionAction(ITaskCompletionAction action, bool addBeforeOthers)
	{
	}

	private bool AddTaskContinuationComplex(object tc, bool addBeforeOthers)
	{
		return false;
	}

	private bool AddTaskContinuation(object tc, bool addBeforeOthers)
	{
		return false;
	}

	internal void RemoveContinuation(object continuationObject)
	{
	}

	public static Task<TResult> FromResult<TResult>(TResult result)
	{
		return null;
	}

	public static Task FromException(Exception exception)
	{
		return null;
	}

	public static Task<TResult> FromException<TResult>(Exception exception)
	{
		return null;
	}

	[FriendAccessAllowed]
	internal static Task FromCancellation(CancellationToken cancellationToken)
	{
		return null;
	}

	[FriendAccessAllowed]
	internal static Task<TResult> FromCancellation<TResult>(CancellationToken cancellationToken)
	{
		return null;
	}

	internal static Task<TResult> FromCancellation<TResult>(OperationCanceledException exception)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Task Run(Action action)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Task Run(Action action, CancellationToken cancellationToken)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Task<TResult> Run<TResult>(Func<TResult> function)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Task<TResult> Run<TResult>(Func<TResult> function, CancellationToken cancellationToken)
	{
		return null;
	}

	public static Task Run(Func<Task> function)
	{
		return null;
	}

	public static Task Run(Func<Task> function, CancellationToken cancellationToken)
	{
		return null;
	}

	public static Task<TResult> Run<TResult>(Func<Task<TResult>> function)
	{
		return null;
	}

	public static Task<TResult> Run<TResult>(Func<Task<TResult>> function, CancellationToken cancellationToken)
	{
		return null;
	}

	public static Task Delay(TimeSpan delay)
	{
		return null;
	}

	public static Task Delay(TimeSpan delay, CancellationToken cancellationToken)
	{
		return null;
	}

	public static Task Delay(int millisecondsDelay)
	{
		return null;
	}

	public static Task Delay(int millisecondsDelay, CancellationToken cancellationToken)
	{
		return null;
	}

	public static Task WhenAll(IEnumerable<Task> tasks)
	{
		return null;
	}

	public static Task WhenAll(params Task[] tasks)
	{
		return null;
	}

	private static Task InternalWhenAll(Task[] tasks)
	{
		return null;
	}

	public static Task<TResult[]> WhenAll<TResult>(IEnumerable<Task<TResult>> tasks)
	{
		return null;
	}

	public static Task<TResult[]> WhenAll<TResult>(params Task<TResult>[] tasks)
	{
		return null;
	}

	private static Task<TResult[]> InternalWhenAll<TResult>(Task<TResult>[] tasks)
	{
		return null;
	}

	public static Task<Task> WhenAny(params Task[] tasks)
	{
		return null;
	}

	public static Task<Task> WhenAny(IEnumerable<Task> tasks)
	{
		return null;
	}

	[FriendAccessAllowed]
	internal static Task<TResult> CreateUnwrapPromise<TResult>(Task outerTask, bool lookForOce)
	{
		return null;
	}
}
