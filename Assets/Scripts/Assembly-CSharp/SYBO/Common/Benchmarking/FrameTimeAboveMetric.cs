namespace SYBO.Common.Benchmarking
{
	public class FrameTimeAboveMetric : BenchmarkMetric<int>
	{
		private float _frameTimeThreshold;

		private int _numberOfOccurences;

		public FrameTimeAboveMetric(float frameTimeThreshold)
		{
		}

		public override void Cleanup()
		{
		}

		public override void Update(float unscaledDeltaTime)
		{
		}

		public override void Sample()
		{
		}
	}
}
