using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class StripedBackgroundColorData : ColorData
	{
		public Color Outline;

		public Color ShadowBottom;

		public Color ShadowLeft;

		public Color ShadowRight;

		public Color HighlightTop;

		[Space]
		public Color backgroundShadow;

		public Color GradientTop;

		public Color GradientBottom;

		public Color Stripes;

		public Color Glow;
	}
}
