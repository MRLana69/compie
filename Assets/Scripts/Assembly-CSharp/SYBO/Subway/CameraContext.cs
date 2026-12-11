using UnityEngine;

namespace SYBO.Subway
{
	public class CameraContext
	{
		public Camera Camera { get; }

		public Vector3 Focus { get; }

		public Transform Anchor { get; set; }

		public Vector3 Position { get; set; }

		public Vector3 FocusOffset { get; set; }

		public float FieldOfView { get; set; }

		public Vector3 Speed { get; set; }

		public CameraContext(Camera camera, Vector3 focus)
		{
		}
	}
}
