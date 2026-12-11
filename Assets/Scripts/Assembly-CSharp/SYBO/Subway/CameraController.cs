using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CameraController : MonoBehaviour
	{
		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private Vector3 _focus;

		[SerializeField]
		private float _shakePower;

		[SerializeField]
		private CameraEffectsController _effects;

		[SerializeField]
		private Transform _arrowRoot;

		[SerializeField]
		private CameraConfig _defaultConfig;

		[SerializeField]
		private CameraConfig _menuConfig;

		[SerializeField]
		private CameraConfigWrapper _flightConfigWrapper;

		[SerializeField]
		private List<CameraConfigEventWrapper> _eventStates;

		[SerializeField]
		private CameraEnvironmentModifier _environmentModifier;

		[SerializeField]
		private BoolVariable _isAlive;

		[SerializeField]
		private BoolVariable _cameraGameplay;

		[SerializeField]
		private Vector3 MenuHandheldDistance;

		[SerializeField]
		private Vector3 MenuHandheldSpeed;

		private Vector3 _menuHandheldOffset;

		private Vector3 _menuHandledRatio;

		private bool _initialized;

		private CharacterInfo _character;

		private CameraContext _context;

		private CameraConfig _config;

		private float _tiltOffset;

		private float _shakeLength;

		private List<CameraConfigWrapper> _configStates;

		private Transform _cameraTransform;

		public Camera Camera => null;

		public CameraEffectsController Effects => null;

		public CameraEnvironmentModifier EnvironmentModifier => null;

		public Transform ArrowRoot => null;

		public bool CameraEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void Initialize(CharacterInfo character)
		{
		}

		public void ResetController()
		{
		}

		public void ResetCameraConfig()
		{
		}

		public void SetCameraConfig(CameraConfig cameraConfig)
		{
		}

		private void OnDestroy()
		{
		}

		public void UpdateGameplay()
		{
		}

		public void UpdateMenu()
		{
		}

		public void WorldReposition(float amount)
		{
		}

		public void Shake(float length)
		{
		}

		public void OnCharacterLand()
		{
		}

		private void HandleConfigStateChanged(CameraConfig config)
		{
		}

		private void UpdateConfig()
		{
		}

		private Vector3 Lerp(Vector3 a, Vector3 b, Vector3 t)
		{
			return default;
		}
	}
}
