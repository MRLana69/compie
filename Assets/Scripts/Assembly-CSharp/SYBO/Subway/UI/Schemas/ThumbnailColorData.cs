using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class ThumbnailColorData : ColorData
	{
		public Color BaseColor;

		public Color GradientTop;

		public Color GradientBottom;

		public Color Glow;

		public LabelFontData TextFontData;
	}
}
