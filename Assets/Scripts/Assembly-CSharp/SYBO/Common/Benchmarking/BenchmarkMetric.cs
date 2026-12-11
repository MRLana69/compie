using System.Collections.Generic;

namespace SYBO.Common.Benchmarking
{
	public abstract class BenchmarkMetric<T> : IBenchmarkMetric
	{
		protected List<T> _samples;

		public virtual void Initialize(int initialSampleCount)
		{
		}

		public virtual void Cleanup()
		{
		}

		public abstract void Update(float unscaledDeltaTime);

		public abstract void Sample();

		public virtual List<string> Serialize()
		{
			return null;
		}
	}
}
