using System.Collections.Generic;

namespace SYBO.Subway.Benchmarking
{
	public static class SubwayBenchmarkContainer
	{
		private class BenchmarkWrapper
		{
			public string BenchmarkName;

			public SubwayBenchmark Benchmark;

			public string ProcessorSheetNamePostfix;
		}

		private static readonly List<BenchmarkWrapper> Benchmarks;

		public static int SelectedBenchmarkIndex { get; private set; }

		public static List<string> BenchmarkNames => null;

		public static string SelectedBenchmarkName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static SubwayBenchmark SelectedBenchmark => null;

		public static string SelectedBencharmProcessorPostfix => null;
	}
}
