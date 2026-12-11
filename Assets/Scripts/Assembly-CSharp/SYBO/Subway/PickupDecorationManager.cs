using System.Collections.Generic;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class PickupDecorationManager
	{
		private const int MinHoursToBeSoon = 48;

		private Dictionary<string, GameObject> _mappingDictionary;

		private Dictionary<string, bool> _timeslotStatus;

		private Dictionary<string, bool> _happeningSoonStatus;

		private Dictionary<string, float> _activationChance;

		private Dictionary<string, PickupDecoration> _decorationMap;

		private bool _anyHappening;

		private bool _anyActive;

		public void Initialize()
		{
		}

		private void HandleProfileLoaded(ProfileModel obj)
		{
		}

		private void OnGameDataProcess()
		{
		}

		public bool AddPickup(Transform parent, string pickupId)
		{
			return false;
		}

		private void AddParentTo(Transform parent, string pickupId)
		{
		}

		public void UpdateDecorations()
		{
		}

		public void RemovePickup(Transform parent, string pickupId)
		{
		}

		public void SetMapping(List<PickupDecorationMapping> mappings)
		{
		}
	}
}
