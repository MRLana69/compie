using System.Collections;
using SYBO.Common.Automation;
using SYBO.Common.Benchmarking;

namespace SYBO.Subway.Benchmarking
{
	public abstract class SubwayBenchmark : Benchmark
	{
		private int _originalScreenTimeout;

		protected int _initialSampleCount;

		protected override int InitialSampleCount => 0;

		public SubwayBenchmark(IAutomationStep[] steps, IBenchmarkMetric[] metrics, IMetricSampler[] samplers)
			: base(null, null, null)
		{
		}

		public override void Initialize()
		{
		}

		public override void Terminate()
		{
		}

		private IEnumerator ReturnToHomeScreen()
		{
			return null;
		}

		protected override IBenchmarkProcessor CreateProcessor()
		{
			return null;
		}
	}
}
