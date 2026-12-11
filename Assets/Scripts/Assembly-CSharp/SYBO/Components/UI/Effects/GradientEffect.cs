using System;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI.Effects
{
	[Obsolete]
	public class GradientEffect : BaseMeshEffect
	{
		public enum GradientDirection
		{
			None = 0,
			Vertical = 1,
			Horizontal = 2,
			DiagonalTopBottom = 3,
			DiagonalBottomTop = 4
		}

		[SerializeField]
		private Color _startColor;

		[SerializeField]
		private Color _endColor;

		[SerializeField]
		private GradientDirection _direction;

		[SerializeField]
		private bool _blendColors;

		public Color StartColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Color EndColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public GradientDirection Direction
		{
			get
			{
				return GradientDirection.None;
			}
			set
			{
			}
		}

		public bool BlendColors
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override void ModifyMesh(VertexHelper vh)
		{
		}

		private float GetFactor(Vector3 position, Vector3 min, Vector3 max)
		{
			return 0f;
		}
	}
}
