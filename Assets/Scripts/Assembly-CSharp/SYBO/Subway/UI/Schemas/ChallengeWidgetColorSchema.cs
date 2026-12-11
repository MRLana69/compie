using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class ChallengeWidgetColorSchema : UIColorSchema, IMilestoneColorDataProvider
	{
		public Color BackgroundColor;

		public Color StripedBackgroundColor;

		public Color GlowColor;

		public LabelFontData PrimaryText;

		public Color BubbleBackgroundColor;

		public Color SecondaryText;

		public TimerColorData TimerColorData;

		public Color ScoreBg;

		public Color ScoreText;

		public Color BottomBannerBgTop;

		public Color BottomBannerBgBottom;

		public LabelFontData ClaimRewardText;

		public MilestoneColorData ChallengeIcon;

		public ChallengeTierColorData ChallengeTierColorData;

		public ChallengeEventWidgetColorData EventListColorData;

		public MilestoneColorData GetMilestoneColorData()
		{
			return null;
		}
	}
}
