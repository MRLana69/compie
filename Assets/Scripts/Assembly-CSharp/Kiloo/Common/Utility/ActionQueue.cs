using System;
using System.Collections.Generic;

namespace Kiloo.Common.Utility
{
	public class ActionQueue
	{
		private readonly LinkedList<Action<Action>> actionQueue;

		private bool _running;

		public int Count => 0;

		public void AddAction(Action<Action> action)
		{
		}

		public void AddAllActionsFromQueue(ActionQueue queue)
		{
		}

		public void Clear()
		{
		}

		public void AddAndRunSequentially(Action<Action> action)
		{
		}

		public void RunSequentially(Action callback = null)
		{
		}

		public void RunParallel(Action callback = null)
		{
		}
	}
}
