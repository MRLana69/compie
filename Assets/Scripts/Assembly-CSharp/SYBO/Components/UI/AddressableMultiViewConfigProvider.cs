using System;
using SYBO.Subway.AssetManagement;

namespace SYBO.Components.UI
{
	public class AddressableMultiViewConfigProvider : ViewConfigProvider
	{
		private AbstractAssetLoaderGroup _viewConfigLoader;

		private Action<ViewConfig> _onDone;

		private string _latestRequest;

		public override void LoadView(string id, Action<ViewConfig> onDone)
		{
		}

		public override bool IsLoading()
		{
			return false;
		}

		public void CancelLoading()
		{
		}

		private void OnRequestSuccess(AssetRequest request)
		{
		}

		private void OnRequestError(AssetRequest request)
		{
		}

		public override void UnloadView(string id)
		{
		}
	}
}
