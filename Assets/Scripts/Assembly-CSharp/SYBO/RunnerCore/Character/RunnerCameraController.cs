using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class RunnerCameraController : MonoBehaviour
	{
		[SerializeField]
		private CharacterMotor _characterMotion;

		[SerializeField]
		private RunnerCameraConfig _config;

		[SerializeField]
		private CameraZoneDetector _detector;

		private float _cameraCurrentHeight;

		private float _cameraCurrentX;

		private float _cameraTargetX;

		private float _cameraMiddleLanePosition;

		[SerializeField]
		private float _maxOffsetY;

		[SerializeField]
		private float _minOffsetYScale;

		private float _velocityY;

		public Transform TargetTransform => null;

		public Vector3 DefaultCameraOffset => default;

		public void ResetPosition()
		{
		}

		public void MoveThroughPortal(Vector3 oldCharacterCenterPosition)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void UpdateCamera()
		{
		}

		private float TraceHeight(Vector3 characterRootPosiition)
		{
			return 0f;
		}

		private void UpdateCamera(Vector3 characterPosition)
		{
		}

		private void DebugLine(Vector3 from, Vector3 to, Color color, float duration)
		{
		}

		private void DebugRay(Vector3 origin, Vector3 direction, Color color, float duration)
		{
		}
	}
}
