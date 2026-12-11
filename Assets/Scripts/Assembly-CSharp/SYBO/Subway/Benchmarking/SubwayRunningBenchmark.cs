using SYBO.Common.Automation;
using SYBO.Common.Benchmarking;

namespace SYBO.Subway.Benchmarking
{
	public class SubwayRunningBenchmark : SubwayBenchmark
	{
		private const float DefaultDurationSeconds = 600f;

		private const float DefaultSampleInterval = 0.5f;

		private float _durationSeconds;

		private float _sampleInterval;

		public override bool RequiresConfirmation => false;

		public override string ConfirmationMessage => null;

		public SubwayRunningBenchmark(float durationSeconds = 600f, float sampleInterval = 0.5f)
			: base(null, null, null)
		{
		}

		private static IAutomationStep[] GenerateSteps(float runLength)
		{
			return null;
		}

		private static IBenchmarkMetric[] GenerateMetrics()
		{
			return null;
		}
	}
}
