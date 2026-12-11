using System;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class Background
	{
		public float SkylineLeftLimit;

		public float SkylineRightLimit;

		public Shader LayerCommonMaterialShader;

		public float LayerSpacing;

		public BackgroundLayer[] Layers;

		public float GradientTop;

		public float GradientBottom;

		public Color GradientTopColor;

		public Color GradientBottomColor;

		public BackgroundCulling[] Culling;

		public Color BackgroundCullingColor;
	}
}
