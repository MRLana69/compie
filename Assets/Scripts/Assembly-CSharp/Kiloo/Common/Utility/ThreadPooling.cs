using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Kiloo.Common.Utility
{
	[ExecuteInEditMode]
	public class ThreadPooling : MonoBehaviour
	{
		public delegate void ProgressDelegate(Action progress);

		private class Task
		{
			public Action process;

			public StackTrace stackTrace;
		}

		private static ThreadPooling s_instance;

		private readonly List<Action> LockedTasks;

		private readonly List<Action> Tasks;

		private readonly List<Exception> LockedExceptions;

		private readonly List<Exception> Exceptions;

		private static int _numThreads;

		public static void QueueUserWorkItem(Action task, Action callback)
		{
		}

		public static void QueueUserWorkItemWithProgress(Action<ProgressDelegate> task, Action callback)
		{
		}

		private void RunAsync(Action<ProgressDelegate> task, Action callback)
		{
		}

		private static void RunAction(object newTask)
		{
		}

		public static void Foreach<T>(IList<T> elements, Action<T, ProgressDelegate> iterate, Action callback)
		{
		}

		public static void For(int start, int end, Action<int, ProgressDelegate> iterate, Action callback)
		{
		}

		private void Update()
		{
		}

		public static void Destroy()
		{
		}
	}
}
