namespace SYBO.Common.Automation.Steps
{
	public class WaitForSecondsStep : AutomationStep
	{
		private float _durationSeconds;

		private float _elapsedDurationSeconds;

		public WaitForSecondsStep(float durationSeconds)
		{
		}

		public override void Cleanup()
		{
		}

		public override void Update(float unscaledDeltaTime)
		{
		}
	}
}
