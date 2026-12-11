using System;
using System.Collections;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway
{
	public class SpeedupPowerEffect : PowerEffect
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private MovementAbility _speedAbility;

		[SerializeField]
		private bool _playSpeedStripes;

		[SerializeField]
		private float _speedAdjustmentDuration;

		[SerializeField]
		private EventChannel _jetpackEnabled;

		[SerializeField]
		private EventChannel _jetpackDisabled;

		[SerializeField]
		private EventChannel _pogostickEnabled;

		[SerializeField]
		private EventChannel _pogostickDisabled;

		[SerializeField]
		private EventChannel _speedChangeEventChannel;

		private Coroutine _speedRoutine;

		private MovementAbilityInstance _abilityInstance;

		public override void OnActivated()
		{
		}

		public override void OnDeactivated()
		{
		}

		private void IncreaseSpeed()
		{
		}

		private void DecreaseSpeed()
		{
		}

		private IEnumerator AdjustSpeed(bool rising, Action onDone = null)
		{
			return null;
		}

		private void PauseVisuals()
		{
		}

		private void ResumeVisuals()
		{
		}
	}
}
