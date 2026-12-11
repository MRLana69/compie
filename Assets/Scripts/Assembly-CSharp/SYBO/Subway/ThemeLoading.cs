using SYBO.Subway.AssetManagement;

namespace SYBO.Subway
{
	internal class ThemeLoading : ThemeSystemStep
	{
		public ThemeConfig Current;

		private AbstractAssetLoader<ThemeConfig> _loader;

		private string _id;

		public ThemeLoading(string id)
		{
		}

		private string ToConfigAssetId(string id)
		{
			return null;
		}

		public void RegisterFallback(string id, string otherId)
		{
		}

		private void OnLoaded(ThemeConfig config)
		{
		}

		private void OnFailed()
		{
		}

		public override void Clean()
		{
		}

		protected override void OnExecute()
		{
		}

		public float GetLoadingProgress()
		{
			return 0f;
		}
	}
}
