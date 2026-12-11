using System.Collections;
using SYBO.Common;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway
{
	public class GliderPowerEffect : PowerEffect
	{
		[SerializeField]
		private GliderAbility _gliderAbility;

		[SerializeField]
		private EventChannel _jetpackEnabled;

		[SerializeField]
		private EventChannel _jetpackDisabled;

		[SerializeField]
		private EventChannel _pogostickEnabled;

		[SerializeField]
		private EventChannel _pogostickDisabled;

		private GliderAbilityInstance _gliderAbilityInstance;

		private RunHoverboardEventPropagator _hoverboardController;

		private MainCharacterSystem _characterSystem;

		private EnemySystem _enemySystem;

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

		private void Awake()
		{
		}

		public override void OnActivated()
		{
		}

		private IEnumerator StartFallDelayed()
		{
			return null;
		}

		public override void OnDeactivated()
		{
		}

		private void OnCharacterFallStarted()
		{
		}

		private void OnCharacterLand()
		{
		}

		private void PauseEffect()
		{
		}

		private void ResumeEffect()
		{
		}
	}
}
