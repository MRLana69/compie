using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class ChallengeEventWidgetColorData : ColorData
	{
		public Color ScoreTypeBg;

		public Color RewardsInfoBg;

		public Color LockedOverlay;

		public Color LockedInfoBg;

		public StripedBackgroundColorData WidgetBgColorData;
	}
}
