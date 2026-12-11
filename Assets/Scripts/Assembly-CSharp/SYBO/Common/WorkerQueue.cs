using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using SYBO.Components.Utilities;

namespace SYBO.Common
{
	public class WorkerQueue : SingletonMonoBehaviour<WorkerQueue>
	{
		public class Task
		{
			public enum TaskState
			{
				Queued = 0,
				Executing = 1,
				Done = 2
			}

			public IEnumerator Enumerator;

			public TaskState State;
		}

		private Task _activeTask;

		private Queue<Task> _tasks;

		private Stopwatch _stopwatch;

		public float MaxTimePerIteration_ms;

		[CompilerGenerated]
		private Action m_OnWorkDone;

		public bool HasQueuedWork => false;

		public event Action OnWorkDone
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public Task Enqueue(IEnumerator enumerator)
		{
			return null;
		}

		public void Process()
		{
		}

		private void Update()
		{
		}
	}
}
