using SYBO.Common.Benchmarking;

namespace SYBO.Common.Automation.Samplers
{
	public class IntervalSampler : IMetricSampler
	{
		private float _sampleInterval;

		protected float _timeSinceLastSample;

		public IntervalSampler(float sampleInterval)
		{
		}

		public void Initialize()
		{
		}

		public void Cleanup()
		{
		}

		public virtual bool Update(float unscaledDeltaTime)
		{
			return false;
		}
	}
}
