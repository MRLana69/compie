using System.Collections;
using System.Collections.Generic;

namespace System.Threading;

public sealed class Timer : MarshalByRefObject, IDisposable
{
	private sealed class TimerComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return 0;
		}
	}

	private sealed class Scheduler
	{
		private static Scheduler instance;

		private SortedList list;

		private ManualResetEvent changed;

		public static Scheduler Instance => null;

		static Scheduler()
		{
		}

		private Scheduler()
		{
		}

		public void Remove(Timer timer)
		{
		}

		public void Change(Timer timer, long new_next_run)
		{
		}

		private int FindByDueTime(long nr)
		{
			return 0;
		}

		private void Add(Timer timer)
		{
		}

		private int InternalRemove(Timer timer)
		{
			return 0;
		}

		private static void TimerCB(object o)
		{
		}

		private void SchedulerThread()
		{
		}

		private void ShrinkIfNeeded(List<Timer> list, int initial)
		{
		}
	}

	private static readonly Scheduler scheduler;

	private TimerCallback callback;

	private object state;

	private long due_time_ms;

	private long period_ms;

	private long next_run;

	private bool disposed;

	private const long MaxValue = 4294967294L;

	public Timer(TimerCallback callback, object state, int dueTime, int period)
	{
	}

	public Timer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period)
	{
	}

	private void Init(TimerCallback callback, object state, long dueTime, long period)
	{
	}

	public bool Change(int dueTime, int period)
	{
		return false;
	}

	public bool Change(TimeSpan dueTime, TimeSpan period)
	{
		return false;
	}

	public void Dispose()
	{
	}

	private bool Change(long dueTime, long period, bool first)
	{
		return false;
	}

	internal void KeepRootedWhileScheduled()
	{
	}

	private static long GetTimeMonotonic()
	{
		return 0L;
	}
}
