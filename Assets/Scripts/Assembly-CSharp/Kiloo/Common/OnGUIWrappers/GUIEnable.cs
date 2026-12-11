using System;

namespace Kiloo.Common.OnGUIWrappers
{
	public class GUIEnable : IDisposable
	{
		private bool PreviousState { get; set; }

		public GUIEnable(bool newState)
		{
		}

		public void Dispose()
		{
		}
	}
}
