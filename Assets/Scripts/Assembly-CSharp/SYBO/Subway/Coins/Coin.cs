using System;
using System.Runtime.CompilerServices;
using SYBO.Subway.Characters;
using SYBO.Subway.Pickups;
using UnityEngine;

namespace SYBO.Subway.Coins
{
	public class Coin : MonoBehaviour
	{
		private class CoinMagnetMovement
		{
			private Game _game;

			private Character _character;

			private Transform _coinTransform;

			private bool _usedForSuperSneakers;

			private bool _active;

			private Vector3 _startPosition;

			private Vector3 _endPositionOffset;

			private float _startTime;

			private float _duration;

			[CompilerGenerated]
			private Action m_OnComplete;

			public event Action OnComplete
			{
				[CompilerGenerated]
				add
				{
				}
				[CompilerGenerated]
				remove
				{
				}
			}

			public CoinMagnetMovement(Transform coinTransform, Vector3 endPositionOffset, bool usedForSuperSneakers)
			{
			}

			public void Activate(float pullSpeed)
			{
			}

			public void Update()
			{
			}

			public void Reset()
			{
			}
		}

		public const float QA_X_OFFSET = 5f;

		private const float DEACTIVATION_Z_DISTANCE = 10f;

		[SerializeField]
		private PickupRotate _pickupRotate;

		[SerializeField]
		private TrackObject _trackObject;

		[SerializeField]
		private PickupDefault _pickupDefault;

		[SerializeField]
		private CoinRenderer _coinRenderer;

		[SerializeField]
		private Collider _collider;

		private bool _active;

		private Character _character;

		private Transform _transform;

		private CoinCurve _curve;

		private CoinMagnetMovement _coinMagnetMovement;

		private CoinMagnetMovement _superSneakerMagnetMovement;

		private bool _isInitialized;

		protected void Awake()
		{
		}

		public void UpdateCoin(float time, float characterZ, float characterGamePositionZ, bool lowPerformanceLevel)
		{
		}

		public void OnDestroy()
		{
		}

		public void ToggleRenderer(bool enabled)
		{
		}

		public void SetCurve(CoinCurve curve)
		{
		}

		public void Deactivate(bool trackObjectDeactivated = false)
		{
		}

		public void Activate(bool trackObjectActivated = false)
		{
		}

		public void MoveToMagnet(float pullSpeed)
		{
		}

		public void MoveToSuperSneakers(float pullSpeed)
		{
		}

		public void Initialize()
		{
		}

		private void TrackObject_OnActivate()
		{
		}

		private void TrackObject_OnDeactivate()
		{
		}

		public void Pickup(CharacterPickupParticles pickupParticles)
		{
		}

		private void MagnetMovement_OnComplete()
		{
		}

		private void SuperSneakersMagnetMovement_OnComplete()
		{
		}
	}
}
