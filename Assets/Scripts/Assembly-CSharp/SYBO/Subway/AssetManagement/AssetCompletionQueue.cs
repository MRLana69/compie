using System.Collections.Generic;

namespace SYBO.Subway.AssetManagement
{
	public class AssetCompletionQueue
	{
		private List<AssetRequest> _delayedCompletion;

		private List<AssetRequest> _regularCompletion;

		private List<AssetRequest> _regularUnload;

		private List<AssetRequest> _tempDelayedCompletion;

		private List<AssetRequest> _tempRegularCompletion;

		private List<AssetRequest> _tempRegularUnload;

		public void RegisterDelayed(AssetRequest request)
		{
		}

		public void RegisterCompletion(AssetRequest request)
		{
		}

		public void RegisterUnload(AssetRequest request)
		{
		}

		public void Process()
		{
		}
	}
}
