using UnityEngine;

namespace SYBO.Common.Utilities
{
	public struct GameObjectPositionWrapper
	{
		public GameObject GameObject;

		public Vector3 Position;

		public bool ParentIsSelector;

		public GameObjectPositionWrapper(GameObject gameObject, bool parentIsSelector = false)
		{
			GameObject = null;
			Position = default;
			ParentIsSelector = false;
		}

		public GameObjectPositionWrapper(Component component, bool parentIsSelector = false)
		{
			GameObject = null;
			Position = default;
			ParentIsSelector = false;
		}
	}
}
