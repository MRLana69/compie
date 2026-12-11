using UnityEngine;

namespace Kiloo
{
	public abstract class BaseTransformValueResetter : IValueResetter<Transform>
	{
		protected SpaceType _spaceType;

		protected BaseTransformValueResetter(SpaceType spaceType)
		{
		}

		public void Init(Transform transform)
		{
		}

		protected abstract void OnInitWorldSpace(Transform transform);

		protected abstract void OnInitLocalSpace(Transform transform);

		public void ResetValues(Transform transform)
		{
		}

		protected abstract void OnResetWorldSpace(Transform transform);

		protected abstract void OnResetLocalSpace(Transform transform);
	}
}
