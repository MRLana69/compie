using UnityEngine;

namespace SYBO.RunnerCore.Utilities
{
	[ExecuteInEditMode]
	public class AutoLayoutChildren : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _direction;

		[SerializeField]
		private float _spacing;

		public bool BackToBack;

		public void LayoutChildren()
		{
		}

		public static AutoLayoutChildren GetAutoLayoutRoot()
		{
			return null;
		}
	}
}
