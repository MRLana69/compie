using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class CalendarWidgetColorSchema : UIColorSchema
	{
		public BackgroundLabelColorData TopRibbonHeader;

		public Color BodyText;

		public SkinRewardColorData[] MegaReward;

		public SkinRewardColorData[] RegularReward;

		public BackgroundLabelColorData CompletedOverlay;

		public Color MenuButtonBackground;
	}
}
