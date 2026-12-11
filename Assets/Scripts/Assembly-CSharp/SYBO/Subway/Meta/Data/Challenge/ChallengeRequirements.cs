using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Subway.Meta.Characters;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class ChallengeRequirements
	{
		[DataMember]
		[IgnoreIfDefault]
		public RequirementsCollection Access;

		[DataMember]
		[IgnoreIfDefault]
		public RequirementsCollection Participation;

		[IgnoreIfDefault]
		[DataMember]
		public RequirementsCollection Progress;

		[DataMember]
		[IgnoreIfDefault]
		public Dictionary<string, CooldownItem> CooldownItems;

		[DataMember]
		public DateTime LastCooldownCostReset;

		public void Populate()
		{
		}

		public int GetRequiredMultiplier()
		{
			return 0;
		}

		public bool HasRequiredItems()
		{
			return false;
		}

		public bool HasRequiredCharacters()
		{
			return false;
		}

		public bool HasRequiredHoverboards()
		{
			return false;
		}

		public string[] GetRequiredCharacters()
		{
			return null;
		}

		public string[] GetRequiredHoverboards()
		{
			return null;
		}

		public string[] GetRequiredItems<T>() where T : RequirementSelectedItem
		{
			return null;
		}

		public int GetCharactersCooldownTime(string itemId)
		{
			return 0;
		}

		public bool IsItemRequired(IItemData item)
		{
			return false;
		}

		private bool IsItemRequired<T>(string itemId) where T : RequirementSelectedItem
		{
			return false;
		}

		public int GetBoardCooldownTime(string itemId)
		{
			return 0;
		}

		public int GetItemCooldownTime<T>(string itemId) where T : RequirementSelectedItem
		{
			return 0;
		}

		public Currency GetCharacterSkipCost(string itemId, DateTime now, bool alternativeCost = false)
		{
			return null;
		}

		public Currency GetBoardSkipCost(string itemId, DateTime now, bool alternativeCost = false)
		{
			return null;
		}

		public int GetItemSkipCostCount<T>(string itemId) where T : RequirementSelectedItem
		{
			return 0;
		}

		public Currency GetItemSkipCost<T>(string itemId, DateTime now, bool alternativeCost = false) where T : RequirementSelectedItem
		{
			return null;
		}

		public bool ResetCooldownItem<T>(string itemId) where T : RequirementSelectedItem
		{
			return false;
		}

		public void SetCooldownItem<T>(string itemId, DateTime cooldownStartTime) where T : RequirementSelectedItem
		{
		}

		public bool IsInCooldown(string itemId, DateTime clientTime)
		{
			return false;
		}

		public bool SetCooldownCostIndex(string itemId, int index)
		{
			return false;
		}

		public CooldownItem GetCooldownItem(string itemId, DateTime clientTime)
		{
			return null;
		}

		public DateTime GetCoolDownEndTime(string itemId, DateTime clientTime)
		{
			return default;
		}

		public bool IsTryableCharacter(string itemId)
		{
			return false;
		}

		public bool IsTryableBoard(string itemId)
		{
			return false;
		}

		public bool IsTryable<T>(string itemId) where T : RequirementSelectedItem
		{
			return false;
		}
	}
}
