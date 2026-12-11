using UnityEngine;

namespace Kiloo
{
	public class PositionValueResetter : BaseTransformValueResetter
	{
		private Vector3 _startPosition;

		public PositionValueResetter(SpaceType spaceType)
			: base(SpaceType.World)
		{
		}

		protected override void OnInitLocalSpace(Transform transform)
		{
		}

		protected override void OnInitWorldSpace(Transform transform)
		{
		}

		protected override void OnResetLocalSpace(Transform transform)
		{
		}

		protected override void OnResetWorldSpace(Transform transform)
		{
		}
	}
}
