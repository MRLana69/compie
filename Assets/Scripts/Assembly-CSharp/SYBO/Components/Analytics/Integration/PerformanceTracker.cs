using SYBO.Subway.Benchmarking;

namespace SYBO.Components.Analytics.Integration
{
	public class PerformanceTracker : IPerformanceTracker
	{
		private const int MaxFrameTimeSampleCount = 10;

		private FramerateTracker _framerateTracker;

		public float AverageInGameFramerate => 0f;

		public float MaxFrameTimeMS => 0f;

		public PerformanceTracker(float maxFrameTimeSampleRangeMS)
		{
		}

		private void Game_OnGameStarted()
		{
		}

		private void Game_OnGameEnded()
		{
		}

		public void Reset()
		{
		}
	}
}
