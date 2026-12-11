using System;
using Info;
using SYBO.Common.StateSystem;
using SYBO.Subway.StateSystem.States.Settings;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States
{
	public class HeadstartState : FlyingState
	{
		private const float ChangeHeightSpeed = 50f;

		private HeadstartStateSettings _settings;

		public Action OnActivateTurboHeadstart;

		public Action OnDeactivateTurboHeadstart;

		public Action OnHidTurboHeadstartButtons;

		private GameObject[] _pickupSpawnPointPrefabInstances;

		private bool _activateTurboHeadstart;

		private bool _deactivateTurboHeadstart;

		private int _turboHeadstart;

		protected override UpgradeType UpgradeType => UpgradeType._notset;

		public int TurboHeadstart => 0;

		public HeadstartState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void Leave(State toState)
		{
		}

		protected override void UpdateFlying(float remainingRatio)
		{
		}

		public void ActivateLongHeadstart()
		{
		}

		private void ExtraHeadstart()
		{
		}

		private void UpdateHeadstart(HeadstartTier tier)
		{
		}

		protected override float GetFlyHeight()
		{
			return 0f;
		}

		protected override float GetFlyingSpeed()
		{
			return 0f;
		}

		public void ResetTurboHeadstart()
		{
		}

		private void InitializePickups()
		{
		}

		private void PlacePickups(float gamePositionZ)
		{
		}

		private float GetFlyHeightFromHeadstart()
		{
			return 0f;
		}

		private void ResetPickups()
		{
		}

		private void SetActivePickupSpawnPointPrefabInstance(int i, bool isActive)
		{
		}

		private void SetFOV()
		{
		}

		private void RevertFOV()
		{
		}
	}
}
