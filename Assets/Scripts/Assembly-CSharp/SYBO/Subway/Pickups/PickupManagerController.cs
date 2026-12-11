using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Subway.Pickups.Pickers;

namespace SYBO.Subway.Pickups
{
	public class PickupManagerController
	{
		private PickupManager _pickupManager;

		private List<Action> _refreshEventSpecificPickupsFunctions;

		public PickupManagerController(PickupManager pickupManager)
		{
		}

		public void Destroy()
		{
		}

		public void Update()
		{
		}

		private void SetupEventSpecificPickups()
		{
		}

		private void AddAnyEventSpecificPickers()
		{
		}

		private void RefreshEventSpecificPickups()
		{
		}

		private void RefreshEventSpecificPickups_SuperMysteryBox()
		{
		}

		private void RefreshEventSpecificPickups_TokenHunt()
		{
		}

		private void RefreshEventSpecificPickups_MysteryPowerup()
		{
		}

		private void RefreshEventSpecificPickups_LetterHuntDaily()
		{
		}

		private bool IsCharacterNameEventActive()
		{
			return false;
		}

		private bool IsCharacterLetterPickupSpawnable()
		{
			return false;
		}

		private void RefreshEventSpecificPickups_LetterHuntCharacter()
		{
		}

		private void PickupManager_OnPickupCollected(object sender, PickupManager.PickupEventArgs args)
		{
		}

		public static IEnumerator RewardDailyLetterCoroutine()
		{
			return null;
		}

		private void PickupManager_OnPickerRemoved(PickerRemoveRequestEventArgs pickerRemoveEvent)
		{
		}
	}
}
