using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class PickupDetector : MonoBehaviour
	{
		[SerializeField]
		private CharacterMotor _motor;

		[SerializeField]
		private CharacterGraphicsController _graphicsController;

		[SerializeField]
		private float _offset;

		[SerializeField]
		private Vector3 _raycastOutsetOffset;

		[SerializeField]
		private float _lookaheadModifier;

		[SerializeField]
		private int _maxNumHitsPerFrame;

		[SerializeField]
		private EventChannel _runStartedEvent;

		[SerializeField]
		private CharacterCollision _characterCollision;

		[SerializeField]
		private bool _debug;

		private Color[] _debugColors;

		private Vector3 _lastPosition;

		private RaycastHit[] _hits;

		private Transform _transform;

		private int _layerMask;

		private int _currentNumberOfHits;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		public void Reset()
		{
		}

		private void CheckCollisions()
		{
		}

		private void PickUpHitPickups()
		{
		}

		private void HandleOnWorldReset(float amount)
		{
		}
	}
}
