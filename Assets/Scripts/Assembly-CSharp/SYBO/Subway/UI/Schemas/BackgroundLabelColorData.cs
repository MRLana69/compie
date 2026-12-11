using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class BackgroundLabelColorData : ColorData
	{
		public Color BackgroundColor;

		public LabelFontData TextColor;
	}
}
