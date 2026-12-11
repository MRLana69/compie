using UnityEngine;

namespace UI.ModelCamera
{
	public class ModelScreenSetup
	{
		private const int NOT_SET_INT_VALUE = -1;

		public Vector3 localPosition { get; set; }

		public Vector3 localScale { get; set; }

		public Vector3 localRotation { get; set; }

		public int localScaleOnAllAxes { get; set; }

		public int modelGoLayer { get; set; }

		public Vector3 cameraLocalPosition { get; set; }

		public Vector3 cameraLocalScale { get; set; }

		public Vector3 cameraLocalRotation { get; set; }

		public void SetupScreen(Transform modelTransform, Transform cameraTransform, int cameraLayer)
		{
		}

		private void SetLocalScale(Transform modelTransform)
		{
		}
	}
}
