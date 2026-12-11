using System;
using System.Collections.Generic;

namespace SYBO.Subway
{
	public class UIFeedbackQueue
	{
		public Action OnDone;

		private List<UIEnqueueFeedback> _queue;

		public void Execute()
		{
		}

		public void Enqueue(UIEnqueueFeedback instance)
		{
		}

		private void OnStepDone(UIEnqueueFeedback instance)
		{
		}

		private void TryToExecuteNextOrFinish()
		{
		}

		public bool HasData()
		{
			return false;
		}

		public void Clear()
		{
		}
	}
}
