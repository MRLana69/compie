using System.Collections.Generic;
using SYBO.Components.UI;

namespace SYBO.Subway.Meta
{
	public class SessionViewWatcher
	{
		public Dictionary<string, int> ViewSeen;

		public void StartSession()
		{
		}

		private void HandleNavigationDone(NavigationContext context)
		{
		}

		public int GetViewSeen(ViewConfig config)
		{
			return 0;
		}

		public int GetViewSeen(string name)
		{
			return 0;
		}

		public void Destroy()
		{
		}
	}
}
