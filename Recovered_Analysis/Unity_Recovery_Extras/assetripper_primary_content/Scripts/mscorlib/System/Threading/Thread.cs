using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Security.Principal;

namespace System.Threading;

[StructLayout((LayoutKind)0)]
public sealed class Thread : CriticalFinalizerObject, _Thread
{
	private static LocalDataStoreMgr s_LocalDataStoreMgr;

	[ThreadStatic]
	private static LocalDataStoreHolder s_LocalDataStore;

	[ThreadStatic]
	internal static CultureInfo m_CurrentCulture;

	[ThreadStatic]
	internal static CultureInfo m_CurrentUICulture;

	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentCulture;

	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentUICulture;

	private InternalThread internal_thread;

	private object m_ThreadStartArg;

	private object pending_exception;

	private IPrincipal principal;

	private int principal_version;

	[ThreadStatic]
	private static Thread current_thread;

	private MulticastDelegate m_Delegate;

	private ExecutionContext m_ExecutionContext;

	private bool m_ExecutionContextBelongsToOuterScope;

	internal bool ExecutionContextBelongsToCurrentScope
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CultureInfo CurrentUICulture => null;

	public CultureInfo CurrentCulture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private InternalThread Internal => null;

	public static Context CurrentContext => null;

	public static Thread CurrentThread => null;

	internal static int CurrentThreadId => 0;

	public bool IsThreadPoolThread => false;

	internal bool IsThreadPoolThreadInternal => false;

	public bool IsAlive => false;

	public bool IsBackground
	{
		set
		{
		}
	}

	public string Name
	{
		set
		{
		}
	}

	public ThreadState ThreadState => ThreadState.Running;

	public int ManagedThreadId => 0;

	private static void AsyncLocalSetCurrentCulture(AsyncLocalValueChangedArgs<CultureInfo> args)
	{
	}

	public Thread(ThreadStart start)
	{
	}

	public Thread(ParameterizedThreadStart start)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Start()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Start(object parameter)
	{
	}

	private void Start(ref StackCrawlMark stackMark)
	{
	}

	internal ExecutionContext.Reader GetExecutionContextReader()
	{
		return default;
	}

	internal ExecutionContext GetMutableExecutionContext()
	{
		return null;
	}

	internal void SetExecutionContext(ExecutionContext value, bool belongsToCurrentScope)
	{
	}

	internal void SetExecutionContext(ExecutionContext.Reader value, bool belongsToCurrentScope)
	{
	}

	private bool JoinInternal(int millisecondsTimeout)
	{
		return false;
	}

	public void Join()
	{
	}

	private static void SleepInternal(int millisecondsTimeout)
	{
	}

	public static void Sleep(int millisecondsTimeout)
	{
	}

	private static bool YieldInternal()
	{
		return false;
	}

	public static bool Yield()
	{
		return false;
	}

	private void SetStartHelper(Delegate start, int maxStackSize)
	{
	}

	internal CultureInfo GetCurrentUICultureNoAppX()
	{
		return null;
	}

	private CultureInfo GetCurrentCultureNoAppX()
	{
		return null;
	}

	private static void nativeInitCultureAccessors()
	{
	}

	public static void MemoryBarrier()
	{
	}

	private void ConstructInternalThread()
	{
	}

	private static Thread GetCurrentThread()
	{
		return null;
	}

	public static int GetDomainID()
	{
		return 0;
	}

	private IntPtr Thread_internal(MulticastDelegate start)
	{
		return (IntPtr)0;
	}

	~Thread()
	{
	}

	private static void SetName_internal(InternalThread thread, string name)
	{
	}

	private static void SpinWait_nop()
	{
	}

	public static void SpinWait(int iterations)
	{
	}

	private void StartInternal(IPrincipal principal, ref StackCrawlMark stackMark)
	{
	}

	private static void SetState(InternalThread thread, ThreadState set)
	{
	}

	private static void ClrState(InternalThread thread, ThreadState clr)
	{
	}

	private static ThreadState GetState(InternalThread thread)
	{
		return ThreadState.Running;
	}

	private static int SystemMaxStackStize()
	{
		return 0;
	}

	private static int GetProcessDefaultStackSize(int maxStackSize)
	{
		return 0;
	}

	private void SetStart(MulticastDelegate start, int maxStackSize)
	{
	}

	public static void BeginCriticalRegion()
	{
	}

	public static void EndCriticalRegion()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private ThreadState ValidateThreadState()
	{
		return ThreadState.Running;
	}
}
