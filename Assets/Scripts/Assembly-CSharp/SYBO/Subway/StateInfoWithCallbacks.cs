using System;
using SYBO.Components.UI;

namespace SYBO.Subway
{
	public class StateInfoWithCallbacks : StateInfo
	{
		public Action OnClose;

		public Action OnOpen;
	}
}
