using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class ChallengeTierColorData : ColorData
	{
		public Sprite ProgressBarOverlaySprite;

		public Color ProgressBarOverlayColor;

		public Color ProgressBarFillColor;
	}
}
