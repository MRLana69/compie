using System;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class FlyingScoreMultiplierUIFeedback : UIEnqueueFeedback
	{
		private ScoreMultiplierType _type;

		private int _value;

		private Action _callback;

		public FlyingScoreMultiplierUIFeedback(ScoreMultiplierType type = ScoreMultiplierType.PermanentMissionSetMultiplier, int value = 1, Action callback = null)
		{
		}

		public override void Execute()
		{
		}

		private void OnAnimationCompleted()
		{
		}

		protected override void Terminate()
		{
		}

		protected override void Dismiss()
		{
		}
	}
}
