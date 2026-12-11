using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;

namespace System.Threading.Tasks;

internal class TaskExceptionHolder
{
	private static readonly bool s_failFastOnUnobservedException;

	private static bool s_domainUnloadStarted;

	private static EventHandler s_adUnloadEventHandler;

	private readonly Task m_task;

	private List<ExceptionDispatchInfo> m_faultExceptions;

	private ExceptionDispatchInfo m_cancellationException;

	private bool m_isHandled;

	internal bool ContainsFaultList => false;

	internal TaskExceptionHolder(Task task)
	{
	}

	private static bool ShouldFailFastOnUnobservedException()
	{
		return false;
	}

	private static void EnsureADUnloadCallbackRegistered()
	{
	}

	private static void AppDomainUnloadCallback(object sender, EventArgs e)
	{
	}

	~TaskExceptionHolder()
	{
	}

	internal void Add(object exceptionObject, bool representsCancellation)
	{
	}

	private void SetCancellationException(object exceptionObject)
	{
	}

	private void AddFaultException(object exceptionObject)
	{
	}

	private void MarkAsUnhandled()
	{
	}

	internal void MarkAsHandled(bool calledFromFinalizer)
	{
	}

	internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException)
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
}
