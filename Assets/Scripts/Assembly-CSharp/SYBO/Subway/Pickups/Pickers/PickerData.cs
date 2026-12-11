using System;
using UnityEngine;

namespace SYBO.Subway.Pickups.Pickers
{
	[Serializable]
	public class PickerData
	{
		[SerializeField]
		internal PickerType _pickerType;

		[SerializeField]
		private PickerEnabledState _pickerEnabledState;

		[SerializeField]
		internal PickupType _pickupType;

		[SerializeField]
		private SpawnDistanceMinToPreviousMode _spawnDistanceMinToPreviousMode;

		[SerializeField]
		private float _spawnDistanceMinToPrevious;

		[SerializeField]
		internal float _probabilityToSpawn;

		[SerializeField]
		protected int _executionOrder;

		public PickerType PickerType => (PickerType)0;

		public PickerEnabledState PickerEnabledState
		{
			get
			{
				return PickerEnabledState.Enabled;
			}
			set
			{
			}
		}

		public PickupType PickupType => (PickupType)0;

		public SpawnDistanceMinToPreviousMode SpawnDistanceMinToPreviousMode
		{
			get
			{
				return SpawnDistanceMinToPreviousMode.ResetAtRunStart;
			}
			set
			{
			}
		}

		public float SpawnDistanceMinToPrevious => 0f;

		public float ProbabilityToSpawn => 0f;

		public int ExecutionOrder => 0;

		public bool IsCompatibleWithSpawnPoint(PickupSpawnPoint pickupSpawnPoint)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		private void DebugLog(string message)
		{
		}
	}
}
