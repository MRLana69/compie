using UnityEngine;

namespace SYBO.Subway
{
	public abstract class CameraModifier : ScriptableObject
	{
		protected const string AssetMenu = "Subway/Camera/Modifiers/";

		private const float FrameCapYMin = -25f;

		private const float FrameCapYMax = 0f;

		public CameraConfig Config { protected get; set; }

		public abstract bool Apply(CameraContext context);

		protected Vector3 ClampPosition(Vector3 position, CameraContext context)
		{
			return default;
		}

		protected static Vector3 AddBias(Vector3 position, Vector3 bias)
		{
			return default;
		}
	}
}
