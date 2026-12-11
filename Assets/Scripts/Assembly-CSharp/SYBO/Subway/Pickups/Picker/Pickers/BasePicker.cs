using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Pickups.Pickers;

namespace SYBO.Subway.Pickups.Picker.Pickers
{
	public abstract class BasePicker : IPicker
	{
		protected PickupManager _pickupManager;

		protected PickerData _pickerData;

		private List<PickupData> _filteredPickupDatas;

		[CompilerGenerated]
		private Action<PickerRemoveRequestEventArgs> m__onRemoveRequest;

		public int ExecutionOrder => 0;

		public float SpawnDistanceMinToPrevious => 0f;

		public float ProbabilityToSpawn => 0f;

		public string Name => null;

		event Action<PickerRemoveRequestEventArgs> IPicker.OnRemoveRequest
		{
			add
			{
			}
			remove
			{
			}
		}

		protected event Action<PickerRemoveRequestEventArgs> _onRemoveRequest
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

		public void Add(PickupManager pickupManager)
		{
		}

		protected void AddProtected(PickupManager pickupManager, PickerType pickerType)
		{
		}

		public bool UpdatePicker()
		{
			return false;
		}

		protected void UpdatePickerProtected(List<PickupSpawnPoint> populatedSpawnedPoints = null)
		{
		}

		protected void MaybeChooseSpawnPoint(List<PickupSpawnPoint> populatedSpawnedPoints = null)
		{
		}

		private PickupData MaybeChoosePickupDataForSpawnPoint(PickupSpawnPoint pickupSpawnPoint)
		{
			return null;
		}

		protected PickupData ChoosePickupDataBasedUponWeight(List<PickupData> pickupDataList)
		{
			return null;
		}

		protected void TriggerOnRequestRemoval(PickerRemoveRequestEventArgs requestRemovalEvent)
		{
		}
	}
}
