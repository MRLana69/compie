using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Entities;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway.Meta
{
	[EasyScriptableObject]
	public class MissionTargetHelper : ScriptableObjectSystem
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private EventChannelInt _coinsCollectedEvent;

		[SerializeField]
		private EventChannel _doubleScorePickedEvent;

		[SerializeField]
		private EventChannel _jetpackPickedEvent;

		[SerializeField]
		private EventChannel _keyPickedEvent;

		[SerializeField]
		private EventChannel _magnetPickedEvent;

		[SerializeField]
		private EventChannel _mysteryBoxPickedEvent;

		[SerializeField]
		private EventChannel _pogoStickPickedEvent;

		[SerializeField]
		private EventChannel _sneakersPickedEvent;

		[SerializeField]
		private EventChannel _wordTokenPickedEvent;

		[SerializeField]
		private EventChannel _missionSkipped;

		[SerializeField]
		private EventChannel _blockerPassed;

		[SerializeField]
		private EntityType _barrierType;

		[SerializeField]
		private EntityType _bushType;

		[SerializeField]
		private EntityType _lightType;

		[SerializeField]
		private EntityType _trainType;

		[SerializeField]
		private EntityType _movingTrainType;

		[SerializeField]
		private EntityType _powerBoxType;

		[CompilerGenerated]
		private Action<MissionTarget, int> m_TargetUpdate;

		[CompilerGenerated]
		private Action<MissionTarget> m_TargetReset;

		private readonly List<KeyValuePair<EventChannel, UnityAction>> _eventCallbacks;

		private float _runTimeTotal;

		private int _runTimeValue;

		private RunSessionData _runSessionData;

		public event Action<MissionTarget, int> TargetUpdate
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

		public event Action<MissionTarget> TargetReset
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

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void OnRunPointsChanged()
		{
		}

		private void HandleCoinsCollected(int coins)
		{
		}

		public void HandlePickup(MissionTarget target, bool isPowerup)
		{
		}

		public void HandleEvent(MissionTarget target, int amount = 1)
		{
		}

		private void HandleVariable(int amount, MissionTarget increaseTarget, MissionTarget decreaseTarget)
		{
		}

		private void HandleVariable(long amount, MissionTarget increaseTarget, MissionTarget decreaseTarget)
		{
		}

		public void HandleRunTime(float delta)
		{
		}

		public void HandleCharacterJump(CharacterMotorEvents.JumpEventData jumpEventData)
		{
		}

		public void HandleCharacterRoll()
		{
		}

		public void HandleCharacterLand()
		{
		}

		public void HandleCharacterStumble(DeathCause cause)
		{
		}

		public void HandleCharacterChangedLane()
		{
		}

		private void HandleCurrencyUpdated(Currency currency, int delta, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void HandleWordHuntCompleted()
		{
		}

		private void HandleChallengeUpdated(string challengeId, RewardState rewardState)
		{
		}

		private void HandleHighscoreChanged(long score)
		{
		}

		private void Notify(MissionTarget target, int amount)
		{
		}

		private void Reset(MissionTarget target)
		{
		}
	}
}
