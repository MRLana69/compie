using UnityEngine;

namespace Kiloo
{
	public class RotationValueResetter : BaseTransformValueResetter
	{
		private Vector3 _startRotation;

		public RotationValueResetter(SpaceType spaceType)
			: base(SpaceType.World)
		{
		}

		protected override void OnInitWorldSpace(Transform transform)
		{
		}

		protected override void OnInitLocalSpace(Transform transform)
		{
		}

		protected override void OnResetWorldSpace(Transform transform)
		{
		}

		protected override void OnResetLocalSpace(Transform transform)
		{
		}
	}
}
