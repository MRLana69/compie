using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway.Meta
{
	[EasyScriptableObject]
	public class MissionConditionHelper : ScriptableObjectSystem
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private EventChannel _scoreBoosterAdded;

		[SerializeField]
		private EventChannel _coinPickedEvent;

		[SerializeField]
		private EventChannel _doubleJumpPickedEvent;

		[SerializeField]
		private EventChannel _jetpackPickedEvent;

		[SerializeField]
		private EventChannel _magnetPickedEvent;

		[SerializeField]
		private EventChannel _pogoStickPickedEvent;

		[SerializeField]
		private EventChannel _sneakersPickedEvent;

		[SerializeField]
		private EventChannel _jetpackEnabledEvent;

		[SerializeField]
		private EventChannel _jetpackDisabledEvent;

		[SerializeField]
		private EventChannel _magnetEnabledEvent;

		[SerializeField]
		private EventChannel _magnetDisabledEvent;

		[SerializeField]
		private EventChannel _pogoStickEnabledEvent;

		[SerializeField]
		private EventChannel _pogoStickDisabledEvent;

		[SerializeField]
		private EventChannel _sneakersEnabledEvent;

		[SerializeField]
		private EventChannel _sneakersDisabledEvent;

		[CompilerGenerated]
		private Action<MissionCondition> m_ConditionReset;

		private MissionCondition _conditionMask;

		private readonly List<KeyValuePair<EventChannel, UnityAction>> _eventCallbacks;

		public event Action<MissionCondition> ConditionReset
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

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		public bool ConditionCheck(MissionCondition condition)
		{
			return false;
		}

		public void ResetConditions()
		{
		}

		public void HandleCharacterJump(CharacterMotorEvents.JumpEventData jumpEventData)
		{
		}

		public void HandleCharacterRoll()
		{
		}

		private void HandleCharacterFly()
		{
		}

		private void HandleFallStarted()
		{
		}

		private void HandleCharacterLand()
		{
		}

		public void HandleCharacterChangedLane()
		{
		}

		private void ToggleOn(MissionCondition condition)
		{
		}

		private void ToggleOff(MissionCondition condition)
		{
		}

		private void Reset(MissionCondition condition)
		{
		}
	}
}
