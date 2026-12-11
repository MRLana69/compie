using System;

namespace SYBO.Subway
{
	public abstract class UIEnqueueFeedback
	{
		public Action<UIEnqueueFeedback> OnDone;

		public abstract void Execute();

		protected abstract void Dismiss();

		private void NotifyDone()
		{
		}

		protected virtual void Terminate()
		{
		}
	}
}
