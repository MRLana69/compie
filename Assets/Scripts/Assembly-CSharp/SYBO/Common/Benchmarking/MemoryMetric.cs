using System.Collections.Generic;

namespace SYBO.Common.Benchmarking
{
	public class MemoryMetric : BenchmarkMetric<int>
	{
		public override void Sample()
		{
		}

		public override void Update(float unscaledDeltaTime)
		{
		}

		public override List<string> Serialize()
		{
			return null;
		}
	}
}
