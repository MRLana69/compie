using System;
using System.Collections.Generic;
using Info;
using SYBO.Common.StateSystem;
using SYBO.Subway.Inputs;
using SYBO.Subway.StateSystem.States.Settings;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States
{
	public abstract class FlyingState : InGameState
	{
		private const float MaxJetpackFlightDurationIncreaseSeconds = 4f;

		private FlyingStateSettings _settings;

		public Action OnStart;

		public Action OnStop;

		public Action OnFlyAheadStart;

		public Action<float> OnFlyAheadUpdate;

		private ActivePowerup _powerup;

		private List<Action> _startHandlers;

		protected float _flyAheadDistance;

		protected float _speedPositionAdjustment;

		private float _startGamePositionZ;

		protected int _targetGamePositionZ;

		private float _startY;

		private Vector3 _startCameraOffset;

		private float _startCameraAimOffset;

		private SmoothDampFloat _smoothCameraX;

		private Vector3 _cameraPositionStart;

		private Vector3 _cameraTargetStart;

		private bool _hasExploded;

		protected FlyingStateSettings FlyingStateSettings => null;

		protected abstract UpgradeType UpgradeType { get; }

		public int TargetGamePositionZ => 0;

		public FlyingState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void OnUpdate()
		{
		}

		private void UpdateFlyAhead(float remainingRatio)
		{
		}

		protected virtual void UpdateFlying(float remainingRatio)
		{
		}

		private float GetRatioRemainingForFlyAhead()
		{
			return 0f;
		}

		private float GetRatioRemainingForFlying()
		{
			return 0f;
		}

		protected virtual float GetFlyHeight()
		{
			return 0f;
		}

		public override void HandleSwipe(SwipeDir swipeDir)
		{
		}

		public override void Leave(State toState)
		{
		}

		public void RegisterStartHandler(Action handler)
		{
		}

		protected float GetFlyingDuration()
		{
			return 0f;
		}

		public float GetTotalRemainingRatio()
		{
			return 0f;
		}

		protected abstract float GetFlyingSpeed();

		private void NotifyOnStart()
		{
		}

		private void NotifyOnStop()
		{
		}
	}
}
