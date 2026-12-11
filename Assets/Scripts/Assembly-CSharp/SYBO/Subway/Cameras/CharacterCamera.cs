using System.Collections;
using SYBO.Common.Data;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Cameras
{
	public class CharacterCamera : MonoBehaviour
	{
		public enum CameraState
		{
			Menu = 0,
			DefaultRunning = 1,
			Custom = 2
		}

		public const float DefaultCharacterLookAtAngle = 21.5f;

		public const float DefaultAspectRatio = 0.5625f;

		private const float _HIGH_SPEED_1_FOV = 5f;

		private const float _HIGH_SPEED_1_FOV_SMOOTH_DURATION = 1f;

		private const float _HIGH_SPEED_2_FOV = 10f;

		private const float _HIGH_SPEED_2_FOV_SMOOTH_DURATION = 1f;

		private const float _SMOOTH_DAMP_THRESHHOLD = 0.5f;

		private const float MenuFieldOfView = 71f;

		public const float DefaultFieldOfView = 68f;

		private const float LOW_ASPECT_RATIO = 1.5f;

		private const float HIGH_ASPECT_RATIO = 2.2f;

		private const float FRONTSCREEN_FOV_LOW_ASPECT_RATIO = 71f;

		private const float FRONTSCREEN_FOV_HIGH_ASPECT_RATIO = 80f;

		[SerializeField]
		private float tunnelDelta;

		[SerializeField]
		private MainCamera _mainCamera;

		private Vector3 _position;

		private Vector3 _target;

		public float _speed;

		private float _previousCameraEndYPosition;

		private float _previousCameraEndXRotation;

		private CameraData _currentCameraData;

		[SerializeField]
		private CameraData _defaultCameraData;

		private CameraSpeedType _cameraSpeedType;

		private float _customhighSpeedFOV;

		private CameraState _currentCameraState;

		private float _lastZ;

		private Vector3 _shake;

		private Vector3 _diff;

		private bool _fovGipping;

		private Camera _camera;

		private SmoothDampVector3B _cameraTarget;

		private Vector3 _lastCameraTransformPosition;

		private Vector3 _lastCameraTarget;

		private SmoothDampVector3B _cameraPosition;

		private Character _character;

		private SmoothDampFloat _fieldOfViewSmoothDampFloat;

		private bool _hasSuperSneakers;

		private float _cameraModifierColliderStartGamePositionZ;

		private Curve offsetDeltaCurve;

		private float _cameraModifierColliderEndGamePositionZ;

		private float _cameraModifierY;

		private float _cameraModifierX;

		private Vector3 _previousCameraEndPosition;

		private Vector3 _previousTargetEndPosition;

		private float _tweenTimeTransform;

		private bool _initialized;

		private static CharacterCamera instance;

		private float _lastDeltaYFactor;

		public Vector3 Position
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 Target
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public float Speed => 0f;

		public CameraData CameraData
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public CameraSpeedType CameraSpeedType
		{
			get
			{
				return CameraSpeedType.Normal;
			}
			private set
			{
			}
		}

		public Camera Camera => null;

		public static CharacterCamera Instance => null;

		public Vector3 CameraPositionValue => default;

		public MainCamera MainCamera => null;

		public void SetCameraDataForcefully(CameraData cameraData)
		{
		}

		public void SetCameraDataForcefully(CameraData cameraData, Vector3 cameraLocalPosition, Quaternion cameraLocalRotation)
		{
		}

		public void SetCameraState(CameraState state)
		{
		}

		protected void Awake()
		{
		}

		private CharacterCamera Initialize()
		{
			return null;
		}

		protected void Start()
		{
		}

		private void Character_OnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
		}

		protected void LateUpdate()
		{
		}

		private void DebugLogCameraDetails()
		{
		}

		protected void OnDrawGizmos()
		{
		}

		public void Shake()
		{
		}

		public void ResetShake()
		{
		}

		public void Shake(float intensity)
		{
		}

		public void FOVGip(float time, float multiplier)
		{
		}

		public void SetFOV(float addedFOV)
		{
		}

		private IEnumerator FOVTarget_Coroutine()
		{
			return null;
		}

		public void RevertFOV()
		{
		}

		public void EnterCameraModifierCollider(float colliderLength)
		{
		}

		public void ExitCameraModifierCollider()
		{
		}

		public void CharacterModifierCollection_OnChanged(object sender, CharacterModifierCollectionChangedEventArgs characterModifierCollectionChangedEventArgs)
		{
		}

		public CameraData GetDefaultCameraDataForMenu()
		{
			return null;
		}

		private float GetFOVForAspectRatio(float aspectRatio)
		{
			return 0f;
		}

		public CameraData GetDefaultCameraData()
		{
			return null;
		}
	}
}
