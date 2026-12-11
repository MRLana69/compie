using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI.Effects
{
	public class SquareRepeatImageEffect : BaseMeshEffect
	{
		[SerializeField]
		private Color _color;

		public Color Color
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public override void ModifyMesh(VertexHelper vh)
		{
		}
	}
}
