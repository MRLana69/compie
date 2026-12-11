using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class JumpAbilityPowerEffect : TimeTrackedPowerEffect
	{
		[SerializeField]
		private MainCharacterSystem _characterSystem;

		[SerializeField]
		private JumpAbility _ability;

		[SerializeField]
		private bool _enableJumpMagnet;

		[SerializeField]
		private bool _showSneakers;

		[SerializeField]
		private bool _recoverFromStumble;

		private JumpAbilityInstance _abilityInstance;

		private RunHoverboardEventPropagator _hoverboardController;

		private RunHoverboardEventPropagator HoverboardController
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override void OnActivated()
		{
		}

		public override void OnDeactivated()
		{
		}

		private void HandleJumpStarted(CharacterMotorEvents.JumpEventData jumpEventData)
		{
		}
	}
}
