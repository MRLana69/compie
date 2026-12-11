using System.Collections;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class CharacterInfo : MonoBehaviour
	{
		public UnityEvent OnReset;

		public UnityEventEntityPickedUp OnEntityPickedUp;

		public UnityEventPowerupPickedUp OnPowerupPickedUp;

		[SerializeField]
		private CharacterMotor _characterMotor;

		[SerializeField]
		private CharacterStumble _characterStumble;

		[SerializeField]
		private CharacterGraphicsController _graphicsController;

		[SerializeField]
		private CharacterMotorEvents _characterMotorEvents;

		[SerializeField]
		private EventChannel _characterDiedEvent;

		[SerializeField]
		private EventChannel _pogostickPickedUpEvent;

		[SerializeField]
		private EventChannel _pogostickFinishedEvent;

		[SerializeField]
		private EventChannel _gameStartedRunEvent;

		[SerializeField]
		private EventChannel _gameEndedEvent;

		[SerializeField]
		private EventChannel _characterStumbleTwiceEvent;

		[SerializeField]
		private EventChannel _characterHitEvent;

		[SerializeField]
		private BoolVariable _isAlive;

		[SerializeField]
		private Magnetizer _jumpMagnet;

		private bool _hasPogostick;

		public CharacterMotor Motor => null;

		public CharacterStumble Stumble => null;

		public CharacterGraphicsController Graphics => null;

		public Magnetizer JumpMagnet => null;

		public void Initialize(Vector3 origin)
		{
		}

		public void PreRunSetup(Vector3 origin)
		{
		}

		private void Awake()
		{
		}

		private void Motor_OnDive()
		{
		}

		private void Motor_OnFall()
		{
		}

		private void Motor_OnLand()
		{
		}

		private void StumbleTracker_OnKilled(DeathCause cause)
		{
		}

		private void Motor_OnLowerImpact(CharacterMotorEvents.CollisionEventData eventData)
		{
		}

		private void Motor_OnLaneChangeFrontalImpact(CharacterMotorEvents.CollisionEventData eventData)
		{
		}

		private void Motor_OnSideImpact(CharacterMotorEvents.CollisionEventData eventData)
		{
		}

		private void Motor_OnFrontalImpact(CharacterMotorEvents.CollisionEventData eventData)
		{
		}

		private void CancelPogostick()
		{
		}

		private void HandlePogostickEvent(bool hasPogotstick)
		{
		}

		private IEnumerator WaitForTransitionAndStartRun(float transitionDuration)
		{
			return null;
		}
	}
}
