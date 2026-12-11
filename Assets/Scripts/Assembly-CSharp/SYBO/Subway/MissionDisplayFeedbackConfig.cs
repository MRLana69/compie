using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class MissionDisplayFeedbackConfig
	{
		public float IntroSequenceDelay;

		public float ProgressBarDuration;

		public float CountingUpDelay;

		public float CountTimePerThousand;

		public float MinCountTime;

		public float MaxCountTime;

		public string ProgressFormat;

		public float CompletedTextDelay;

		public float CompletedMinScale;

		public float CompletedMaxScale;

		public float CompletedDuration;

		public float CheckmarkDelay;

		public float ScaleDownDelay;

		public float ScaleDownDuration;

		public float DisplayMinScale;

		public float RestoreDelay;

		public float RestoreDuration;

		public AnimationCurve ScaleAnimationCurve;
	}
}
