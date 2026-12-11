using DG.Tweening;

namespace SYBO.Subway
{
	public class MissionCompletedUIFeedback : UIEnqueueFeedback
	{
		private MissionDisplayWidget _widget;

		private MissionDisplayFeedbackConfig _config;

		private Sequence _completedTextSequence;

		private Sequence _checkMarkSequence;

		public MissionCompletedUIFeedback(MissionDisplayWidget widget, MissionDisplayFeedbackConfig config)
		{
		}

		public override void Execute()
		{
		}

		protected override void Dismiss()
		{
		}

		private void UpdateCompleteGroups()
		{
		}

		private void CompletedTextSequence()
		{
		}

		private void CheckmarkSequence()
		{
		}
	}
}
