using SYBO.Components.Utilities;

namespace SYBO.Common.Automation
{
	public class AutomationController : SingletonMonoBehaviour<AutomationController>
	{
		private IAutomationStepExecutor _executor;

		private bool _skipInitialFrame;

		public bool IsRunning => false;

		public void StartAutomation(IAutomationStepExecutor executor)
		{
		}

		protected void Update()
		{
		}
	}
}
