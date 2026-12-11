using System;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class ModularBackgroundColorSchema : UIColorSchema
	{
		public Color Background;

		public Color Glow;

		public Color Rays;

		public Color Rays_02;
	}
}
