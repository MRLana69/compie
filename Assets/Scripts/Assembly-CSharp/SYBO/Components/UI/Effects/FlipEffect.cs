using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI.Effects
{
	public class FlipEffect : BaseMeshEffect
	{
		public enum FlipType
		{
			None = 0,
			Horizontal = 1,
			Vertical = 2,
			Both = 3
		}

		[SerializeField]
		private FlipType _flip;

		public FlipType Flip
		{
			get
			{
				return FlipType.None;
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
