using UnityEngine;

namespace SYBO.Subway
{
	public class AnimatedTeleportEffectController : TeleportEffectController
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private float _gameSpeedMultiplier;

		[SerializeField]
		private bool _reparentToCharacter;

		[SerializeField]
		private Vector3 _positionOffset;

		[SerializeField]
		private Transform _endEffect;

		[SerializeField]
		private float _minAnimationWaitTime;

		[SerializeField]
		private float _endTime;

		protected Renderer[] _hoverboardRenderers;

		private Vector3 _startPos;

		private float _timer;

		public override void Initialize(CharacterInfo characterInfo)
		{
		}

		private void EnableDisableRenderers(bool value)
		{
		}

		private void Update()
		{
		}

		private void OnTeleportUpdate()
		{
		}

		private void LateUpdate()
		{
		}

		public override void OnLaneChangingFinished()
		{
		}

		private void EndEffect()
		{
		}

		public override void OnLaneChangingStarted(int direction)
		{
		}

		public override void Cleanup()
		{
		}
	}
}
