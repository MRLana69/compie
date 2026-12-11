using SYBO.Common.Automation.Steps;

namespace SYBO.Subway.Automation.Steps
{
	public class OpenCloseUIElementStep : AutomationStep
	{
		public enum UIElementType
		{
			Popup = 0,
			Screen = 1
		}

		private enum StepState
		{
			None = 0,
			WaitingBeforeOpen = 1,
			Open = 2,
			Closed = 3
		}

		private UIElementType _type;

		private string _name;

		private const float DelayBefore = 0.2f;

		private const float OpenTime = 0.2f;

		private const float DelayAfter = 0.2f;

		private float _currentDuration;

		private StepState _currentState;

		private bool _skipFrame;

		public OpenCloseUIElementStep(UIElementType uiElementType, string name)
		{
		}

		public override void Initialize()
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
