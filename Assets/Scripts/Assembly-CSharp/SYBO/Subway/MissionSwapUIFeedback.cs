using System;
using DG.Tweening;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class MissionSwapUIFeedback : UIEnqueueFeedback
	{
		private MissionDisplayWidget _widget;

		private MissionDisplayFeedbackConfig _config;

		private MissionEntry _data;

		private Action _callback;

		private Sequence _swapSequence;

		public MissionSwapUIFeedback(MissionDisplayWidget widget, MissionEntry data, MissionDisplayFeedbackConfig config, Action callback = null)
		{
		}

		public override void Execute()
		{
		}

		private Tween StartScaleDownDisplayTween()
		{
			return null;
		}

		private Tween StartRestoreScaleDisplayTween()
		{
			return null;
		}

		private void SwapInfo()
		{
		}

		private void OnSequenceDone()
		{
		}

		protected override void Dismiss()
		{
		}
	}
}
