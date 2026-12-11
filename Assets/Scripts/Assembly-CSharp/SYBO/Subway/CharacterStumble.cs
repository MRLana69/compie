using System;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.Entities;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class CharacterStumble : MonoBehaviour
	{
		[Serializable]
		public class DeathCauseEvent : UnityEvent<DeathCause>
		{
		}

		private enum State
		{
			Normal = 0,
			Stumbling = 1,
			StumblingToDeath = 2,
			Killed = 3,
			Invincible = 4,
			Reviving = 5
		}

		public DeathCauseEvent OnStumble;

		public UnityEvent OnStumbleRecovered;

		public UnityEvent OnStumbleReset;

		public DeathCauseEvent OnKilled;

		public DeathCauseEvent OnAutoRevive;

		[SerializeField]
		private EventChannel _characterCaughtEvent;

		[SerializeField]
		private EventChannel _characterStumbleEvent;

		[SerializeField]
		private EventChannel _characterHitByMovingTrainEvent;

		[SerializeField]
		private EventChannel _playerAutoReviveEvent;

		[SerializeField]
		private BoolReference _isAlive;

		[SerializeField]
		private bool _startStumbled;

		[SerializeField]
		private float _stumbleDuration;

		[SerializeField]
		private float _stumbleToDeathDuration;

		[SerializeField]
		private float _postReviveInvincibilityDuration;

		[SerializeField]
		private EntityType[] _stumbleEntities;

		[SerializeField]
		private EntityType _movingTrainType;

		[SerializeField]
		private bool _logStumbles;

		[SerializeField]
		private DeathAnimationSet[] _possibleDeathAnimations;

		private float _stumbleTimer;

		private State _state;

		private List<object> _invincibleOwners;

		private List<object> _autoreviveOwners;

		private TutorialSystem _tutorialSystem;

		public DeathCause LastDeathCause { get; private set; }

		public float StumbleDuration { get; private set; }

		public bool IsAlive => false;

		public bool HeadstartAllowed => false;

		public void InitializeStumble()
		{
		}

		public void AddInvincibilityOwner(object owner, bool allowSafeStumble = false)
		{
		}

		public void RemoveInvincibilityOwner(object owner)
		{
		}

		public void SetAutoRevive(object power, bool enable)
		{
		}

		private void AddAutoReviveOwner(object owner)
		{
		}

		private void RemoveAutoReviveOwner(object owner)
		{
		}

		private bool IsAutoReviveEnabled()
		{
			return false;
		}

		public void Stumble(DeathCause cause)
		{
		}

		public void Revive()
		{
		}

		public void Kill(DeathCause cause)
		{
		}

		private void ExecuteAutoRevive()
		{
		}

		public void UpdateStumbleState()
		{
		}

		public void RecoverIfStumbling()
		{
		}

		public void ResetStumbleState()
		{
		}

		public StumbleData GetStumbleData(DeathCause cause)
		{
			return default;
		}

		private StumbleType GetStumbleType(DeathCause cause)
		{
			return StumbleType.Normal;
		}
	}
}
