using SYBO.Common.Automation.Samplers;

namespace SYBO.Subway.Automation.Samplers
{
	public class InGameIntervalSampler : IntervalSampler
	{
		public InGameIntervalSampler(float sampleInterval)
			: base(0f)
		{
		}

		public override bool Update(float unscaledDeltaTime)
		{
			return false;
		}
	}
}
