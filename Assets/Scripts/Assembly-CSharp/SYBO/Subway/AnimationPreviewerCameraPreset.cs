using SYBO.Core.Settings;
using UnityEngine;

namespace SYBO.Subway
{
	public class AnimationPreviewerCameraPreset
	{
		public string Name;

		public SerializableVector3 Position;

		public SerializableVector4 Rotation;

		public float Fov;

		public float Near;

		public float Far;

		public CameraType CameraType;

		public bool IsOrthographic;

		public float OrthographicSize;

		public void CloneSettings(Camera camera)
		{
		}

		public void ApplySettings(Camera camera)
		{
		}
	}
}
