using System;

namespace SYBO.Subway
{
	internal abstract class ThemeSystemStep
	{
		private Action _callback;

		public abstract void Clean();

		public void Execute(Action callback)
		{
		}

		protected abstract void OnExecute();

		protected void Finish()
		{
		}
	}
}
