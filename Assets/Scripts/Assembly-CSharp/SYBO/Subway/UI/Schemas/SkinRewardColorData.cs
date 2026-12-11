using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class SkinRewardColorData : StateColorData
	{
		public StripedBackgroundColorData BackgroundColorData;

		public BackgroundLabelColorData BackgroundLabelColorData;

		public LabelFontData TextColorData;

		public Color OverlayColor;
	}
}
