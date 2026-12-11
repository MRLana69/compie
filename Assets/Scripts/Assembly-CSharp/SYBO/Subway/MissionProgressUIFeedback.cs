using DG.Tweening;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class MissionProgressUIFeedback : UIEnqueueFeedback
	{
		private MissionDisplayWidget _widget;

		private MissionDisplayFeedbackConfig _config;

		private MissionEntry _data;

		private Tween _progressCountTween;

		private Sequence _introSequence;

		private bool _isBarDone;

		private bool _isNumberDone;

		public MissionProgressUIFeedback(MissionEntry data, MissionDisplayWidget widget, MissionDisplayFeedbackConfig config)
		{
		}

		private float GetNormalizedProgress(float progress)
		{
			return 0f;
		}

		public override void Execute()
		{
		}

		private void StartProgress()
		{
		}

		private void OnBarDone()
		{
		}

		private void OnNumberDone()
		{
		}

		private void CheckTermination()
		{
		}

		protected override void Dismiss()
		{
		}

		private void StartScoredProgressAnimation()
		{
		}
	}
}
