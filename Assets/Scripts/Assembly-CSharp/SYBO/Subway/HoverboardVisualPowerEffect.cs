using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway
{
	public class HoverboardVisualPowerEffect : PowerEffect
	{
		private const float LandEventTriggerThreshold = -20f;

		private MainCharacterSystem _characterSystem;

		[SerializeField]
		private bool _selfSetup;

		[SerializeField]
		private RunHoverboardEventPropagator _propagator;

		private RunHoverboardEventPropagator _eventPropagator;

		private CharacterMotor CharacterMotor => null;

		private RunHoverboardEventPropagator EventPropagator => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public override void OnActivated()
		{
		}

		public override void OnDeactivated()
		{
		}

		private void SubscribeToMotorEvents()
		{
		}

		private void UnsubscribeFromMotorEvents()
		{
		}

		private void HandleLand()
		{
		}

		private void HandleLaneChangeStarted(int laneDirection)
		{
		}

		private void HandleLaneChangeFinished()
		{
		}

		private void HandleJumpStarted(CharacterMotorEvents.JumpEventData jumpEventData)
		{
		}
	}
}
