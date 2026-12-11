using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI.Effects
{
	public class RepeatQuadImageEffect : BaseMeshEffect
	{
		[SerializeField]
		private float _offsetX;

		[SerializeField]
		private float _offsetY;

		[SerializeField]
		private int _amount;

		[SerializeField]
		private RepeatQuadType _type;

		public override void ModifyMesh(VertexHelper vh)
		{
		}
	}
}
