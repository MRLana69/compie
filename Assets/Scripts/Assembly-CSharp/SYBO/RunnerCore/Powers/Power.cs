using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Powers
{
	public class Power : MonoBehaviour
	{
		public enum DurationType
		{
			ExpireAfterDuration = 0,
			Permanent = 1
		}

		public enum StatusType
		{
			Inactive = 0,
			Active = 1,
			OnCooldown = 2,
			Expired = 3,
			Paused = 4
		}

		public enum ActivationType
		{
			Immediate = 0,
			DoubleTap = 1,
			Passive = 2
		}

		private PowerEffect[] _effects;

		private float _elapsedTime;

		private float _cooldownTimer;

		private float _timeRatio;

		private PropertyValues _propertyValues;

		private StatusType _statusPriorPause;

		private List<Power> _currentlyPausedBy;

		public string PowerId => null;

		public List<PowerConfig> PausedBy => null;

		public bool CanBePaused => false;

		public PowerConfig Config { get; private set; }

		public StatusType Status { get; private set; }

		public Transform EffectSourceTransform { get; set; }

		public bool IsActiveOrPaused => false;

		public PropertyValues PropertyValues => null;

		public float ActiveDurationRatio => 0f;

		public float CooldownRatio => 0f;

		public void Initialize(PowerConfig config, PropertyValues propertyValues)
		{
		}

		public void Refresh()
		{
		}

		public void UpdateElapsedTime(float time)
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}

		public void Reset()
		{
		}

		public void SetOffCooldown()
		{
		}

		public void UpdatePower()
		{
		}

		public void AdjustDuration(float offset)
		{
		}

		public float TimeLeft()
		{
			return 0f;
		}

		public void Expire()
		{
		}

		public void PauseIfNeeded(Power p)
		{
		}

		public void PauseByHeadstartIfNeeded()
		{
		}

		public void RestartedOnHeadstartEnd()
		{
		}

		public bool IsRandomBoardConfig()
		{
			return false;
		}

		public bool IsRegularBoardConfig()
		{
			return false;
		}

		private bool ShouldBePausedByGroup(PowerConfig otherPowerConfig)
		{
			return false;
		}

		private void RaiseEvents(EventChannel[] events)
		{
		}
	}
}
