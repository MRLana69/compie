using System;

namespace SYBO.Components.UI
{
	public class LibraryViewConfigProvider : ViewConfigProvider
	{
		private Action<ViewConfig> _onDone;

		private AddressableMultiViewConfigProvider _fallbackAddressablesProvider;

		public override void LoadView(string id, Action<ViewConfig> onDone)
		{
		}

		private void OnViewLoaded(ViewConfig viewConfig)
		{
		}

		public override bool IsLoading()
		{
			return false;
		}

		public override void UnloadView(string id)
		{
		}
	}
}
