using System;
using System.Collections.Generic;

namespace SYBO.Subway
{
	internal class ThemeSystemSequence
	{
		private List<ThemeSystemStep> _steps;

		private Action _callback;

		private int _index;

		public void Register(ThemeSystemStep step)
		{
		}

		public void Execute(Action callback)
		{
		}

		private void ExecuteNext()
		{
		}

		private void OnStepDone()
		{
		}

		public void Clean()
		{
		}
	}
}
