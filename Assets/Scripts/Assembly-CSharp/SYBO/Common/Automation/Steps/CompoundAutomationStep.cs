namespace SYBO.Common.Automation.Steps
{
	public class CompoundAutomationStep : IAutomationStep
	{
		private IAutomationStep[] _steps;

		private int _currentStepIndex;

		public bool IsDone => false;

		public CompoundAutomationStep(IAutomationStep[] steps)
		{
		}

		public virtual void Initialize()
		{
		}

		public virtual void Cleanup()
		{
		}

		public void Update(float unscaledDeltaTime)
		{
		}
	}
}
