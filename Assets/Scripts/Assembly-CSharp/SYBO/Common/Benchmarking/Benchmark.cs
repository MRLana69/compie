using SYBO.Common.Automation;

namespace SYBO.Common.Benchmarking
{
	public abstract class Benchmark : AutomationStepExecutor, IBenchmark, IAutomationStepExecutor
	{
		private IBenchmarkMetric[] _metrics;

		private IMetricSampler[] _samplers;

		public IBenchmarkMetric[] Metrics => null;

		protected virtual int InitialSampleCount => 0;

		public static IBenchmarkProcessor Processor { get; set; }

		public static char SeparatorCharacter => '\0';

		public Benchmark(IAutomationStep[] steps, IBenchmarkMetric[] metrics, IMetricSampler[] samplers)
			: base(null)
		{
		}

		public override void Initialize()
		{
		}

		private void InitializeBenchmark(int initialSampleCount)
		{
		}

		public override void Update(float unscaledDeltaTime)
		{
		}

		public override void Terminate()
		{
		}

		protected abstract IBenchmarkProcessor CreateProcessor();
	}
}
