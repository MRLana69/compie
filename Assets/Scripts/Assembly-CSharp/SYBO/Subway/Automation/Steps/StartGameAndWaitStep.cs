using SYBO.Common.Automation.Steps;

namespace SYBO.Subway.Automation.Steps
{
	public class StartGameAndWaitStep : WaitForSecondsStep
	{
		public StartGameAndWaitStep(float durationSeconds)
			: base(0f)
		{
		}

		public override void Update(float unscaledDeltaTime)
		{
		}
	}
}
