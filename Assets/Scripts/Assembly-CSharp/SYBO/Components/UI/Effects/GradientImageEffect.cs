using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI.Effects
{
	public class GradientImageEffect : BaseMeshEffect
	{
		public enum Type
		{
			Horizontal = 0,
			Vertical = 1
		}

		public enum Blend
		{
			Override = 0,
			Add = 1,
			Multiply = 2
		}

		[SerializeField]
		private Type _gradientType;

		[SerializeField]
		private Blend _blendMode;

		[SerializeField]
		private float _offset;

		[SerializeField]
		private Gradient _effectGradient;

		public Blend BlendMode
		{
			get
			{
				return Blend.Override;
			}
			set
			{
			}
		}

		public Gradient EffectGradient
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Type GradientType
		{
			get
			{
				return Type.Horizontal;
			}
			set
			{
			}
		}

		public float Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public override void ModifyMesh(VertexHelper helper)
		{
		}

		internal void ApplyColors(Color colorBegin, Color colorEnd)
		{
		}

		internal (Color, Color) GetColors()
		{
			return default;
		}

		private Color BlendColor(Color colorA, Color colorB)
		{
			return default;
		}
	}
}
