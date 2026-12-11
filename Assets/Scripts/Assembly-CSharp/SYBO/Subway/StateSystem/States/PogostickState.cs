using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Common.StateSystem;
using SYBO.Subway.Inputs;
using SYBO.Subway.Pickups;
using SYBO.Subway.StateSystem.States.Settings;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States
{
	public class PogostickState : InGameState
	{
		private PogostickStateSettings _settings;

		private PickupType[] _pickupWeightedList;

		private GameObject _pickupSpawnPointPrefabInstance;

		public Action OnStart;

		public Action OnHangtime;

		public Action OnStop;

		private List<Action> _startHandlers;

		private Vector3 _startGamePosition;

		private float _endGamePositionZ;

		private bool _reachedHangtime;

		private SmoothDampFloat _smoothCameraX;

		private Vector3 _cameraPositionStart;

		private Vector3 _cameraTargetStartOffset;

		public PogostickState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void OnUpdate()
		{
		}

		public override void Leave(State toState)
		{
		}

		public override void HandleSwipe(SwipeDir swipeDir)
		{
		}

		private void EndPogo()
		{
		}

		private void InitializeSpawnList()
		{
		}

		public void RegisterStartHandler(Action handler)
		{
		}

		private void NotifyOnStart()
		{
		}

		private void NotifyHangtime()
		{
		}

		private void NotifyOnStop()
		{
		}

		private void SpawnCoinRows()
		{
		}

		private void SpawnCoinRow(float z, float height)
		{
		}

		private void SpawnPickup(float endGamePositionZ)
		{
		}

		private void SetActiveForPickupPrefabInstance(bool isActive)
		{
		}

		private IEnumerator RemovePickups(float endPosition)
		{
			return null;
		}
	}
}
