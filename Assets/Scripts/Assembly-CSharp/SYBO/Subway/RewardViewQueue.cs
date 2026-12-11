using System;
using System.Collections.Generic;
using SYBO.Components.UI;

namespace SYBO.Subway
{
	public class RewardViewQueue
	{
		private ViewConfigId _viewAfterQueue;

		private Queue<NavigationContext> _queue;

		private Action _queueEndedCallback;

		private bool _firstView;

		public NavigationContext DisplayedContext { get; private set; }

		public RewardViewQueue(ViewConfigId viewAfterQueue)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public void QueueView(NavigationContext navigationContext)
		{
		}

		public void QueueView(NavigationContext navigationContext, RewardSliceStateInfo stateInfo)
		{
		}

		public void SetQueueEndedCallback(Action queueEndedCallback)
		{
		}

		public void GoThroughQueue()
		{
		}

		private void NavigateTo(NavigationContext navigationContext)
		{
		}

		private void NavigateTo(string viewConfigId)
		{
		}
	}
}
