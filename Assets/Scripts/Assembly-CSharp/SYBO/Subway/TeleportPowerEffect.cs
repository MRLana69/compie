using System.Collections;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway
{
	public class TeleportPowerEffect : PowerEffect
	{
		[SerializeField]
		private MainCharacterSystem _characterSystem;

		[SerializeField]
		private LaneChangeAbility _laneChangeAbility;

		[SerializeField]
		private CollisionAbility _collisionAbility;

		[SerializeField]
		private EventChannel _jetpackEnabled;

		[SerializeField]
		private EventChannel _jetpackDisabled;

		[SerializeField]
		private EventChannel _pogostickEnabled;

		[SerializeField]
		private EventChannel _pogostickDisabled;

		private LaneChangeAbilityInstance _laneChangeAbilityInstance;

		private CollisionAbilityInstance _collisionAbilityInstance;

		private RunHoverboardEventPropagator _hoverboardController;

		private Coroutine _waitForHoverboardRoutine;

		private RunHoverboardEventPropagator HoverboardEventPropagator => null;

		public override void OnActivated()
		{
		}

		public override void OnDeactivated()
		{
		}

		private void PauseEffect()
		{
		}

		private void ResumeEffect()
		{
		}

		private IEnumerator WaitForHoverboardAndInitialize()
		{
			return null;
		}
	}
}
