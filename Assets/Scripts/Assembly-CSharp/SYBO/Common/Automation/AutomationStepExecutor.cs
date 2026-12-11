namespace SYBO.Common.Automation
{
	public class AutomationStepExecutor : IAutomationStepExecutor
	{
		protected IAutomationStep[] _steps;

		private int _currentStepIndex;

		private IAutomationStep _currentStep;

		private float _startTime;

		public virtual bool RequiresConfirmation => false;

		public virtual string ConfirmationMessage => null;

		public bool IsDone => false;

		public float ElapsedDuration => 0f;

		public AutomationStepExecutor(IAutomationStep[] steps)
		{
		}

		public virtual void Initialize()
		{
		}

		public virtual void StartExecution()
		{
		}

		public virtual void Terminate()
		{
		}

		public virtual void Update(float unscaledDeltaTime)
		{
		}
	}
}
