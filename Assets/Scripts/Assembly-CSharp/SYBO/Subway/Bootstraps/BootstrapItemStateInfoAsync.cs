using System;
using SYBO.Components.UI;

namespace SYBO.Subway.Bootstraps
{
	public class BootstrapItemStateInfoAsync : StateInfo
	{
		public Action OnBootstrapItemChanged;

		public float Progress { get; set; }

		public BootstrapItemAsync BootstrapItem { get; private set; }

		private float StartProgress { get; set; }

		private float EndProgress { get; set; }

		public void EndUpdateCurrentItem(BootstrapItemAsync item, float progress)
		{
		}

		public void StartUpdateCurrentItem(BootstrapItemAsync item, float startProgress, float endProgress)
		{
		}

		private void OnBootstrapItemLoading(float val)
		{
		}
	}
}
