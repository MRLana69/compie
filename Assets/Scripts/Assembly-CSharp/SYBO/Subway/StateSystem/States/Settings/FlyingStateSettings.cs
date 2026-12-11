using UnityEngine;

namespace SYBO.Subway.StateSystem.States.Settings
{
	public class FlyingStateSettings : ScriptableSingleton<FlyingStateSettings>
	{
		[SerializeField]
		private float _characterChangeTrackLength;

		[SerializeField]
		private float _flyHeight;

		[SerializeField]
		private float _flyAheadDuration;

		[SerializeField]
		private float _stopBeforeLandingChunkDistance;

		[SerializeField]
		private float _smoothCameraXDuration;

		[SerializeField]
		private float _smoothYDuration;

		[SerializeField]
		private float _cameraAimOffsetY;

		[SerializeField]
		private AnimationCurve _flyAheadCameraMovement;

		public float CharacterChangeTrackLength => 0f;

		public float FlyHeight => 0f;

		public float FlyAheadDuration => 0f;

		public float StopBeforeLandingChunkDistance => 0f;

		public float SmoothCameraXDuration => 0f;

		public float SmoothYDuration => 0f;

		public float CameraAimOffsetY => 0f;

		public AnimationCurve FlyAheadCameraMovement => null;
	}
}
