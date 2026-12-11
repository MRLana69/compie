namespace SYBO.Subway
{
	public class HoverboardHintListener : RunHintListener
	{
		private bool _isHintDisabled;

		public override void StartListening()
		{
		}

		private void HandleMilestoneCompleted(Milestone milestone)
		{
		}

		public override void StopListening()
		{
		}

		public override bool GetCurrentState()
		{
			return false;
		}

		private void HandleHoverboardActivated(bool activated)
		{
		}
	}
}
