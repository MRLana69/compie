using System.Collections.Generic;

namespace SYBO.Common.Benchmarking
{
	public class FPSMetric : BenchmarkMetric<FPSReportEntry>
	{
		private int _currentFrames;

		private float _totalFrameTime;

		private float _minFrameTime;

		private float _maxFrameTime;

		public override void Cleanup()
		{
		}

		public override void Update(float unscaledDeltaTime)
		{
		}

		public override void Sample()
		{
		}

		public override List<string> Serialize()
		{
			return null;
		}
	}
}
