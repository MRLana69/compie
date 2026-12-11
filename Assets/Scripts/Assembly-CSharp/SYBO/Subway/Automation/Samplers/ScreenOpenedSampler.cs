using SYBO.Common.Benchmarking;

namespace SYBO.Subway.Automation.Samplers
{
	public class ScreenOpenedSampler : IMetricSampler
	{
		private bool _shouldSample;

		public void Initialize()
		{
		}

		public void Cleanup()
		{
		}

		public bool Update(float unscaledDeltaTime)
		{
			return false;
		}

		private void UIScreenController_OnNavigateToScreen(string screenId)
		{
		}

		private void UIScreenController_OnPopupShown(string popupId)
		{
		}
	}
}
