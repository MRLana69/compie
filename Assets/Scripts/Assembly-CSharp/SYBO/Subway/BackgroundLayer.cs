using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class BackgroundLayer
	{
		public List<BackgroundLayerObject> Prefabs;

		public BgLayerStyle Style;

		public float Speed;

		public Vector3 Offset;

		public BgLayerColorMode ColorMode;

		public Color Tint;

		public Color GradientA;

		public Color GradientB;
	}
}
