using System;
using SYBO.Common;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class RewardItemData
	{
		[EnumAsString]
		[IgnoreIfDefault]
		[Required]
		public RewardType Type;

		[RewardIDValidator]
		public string ID;

		public int Value;

		[IgnoreIfDefault]
		public int Multiplier;

		[IgnoreIfDefault]
		public bool Claimed;

		public RewardOrigin RewardOrigin { get; set; }

		public bool IsConsumable => false;

		public bool IsCurrency => false;

		public bool HasFlyingFeedback => false;

		public CurrencyType GetCurrencyType()
		{
			return CurrencyType.None;
		}

		public CharacterOutfitIdentifier GetCharacterOutfitId()
		{
			return default;
		}

		public BoardUpgradeIdentifier GetBoardUpgradeId()
		{
			return default;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool MatchesContent(RewardItemData other)
		{
			return false;
		}

		public bool IsCharacter()
		{
			return false;
		}

		public bool IsBoard()
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public RewardItemData Clone()
		{
			return null;
		}

		public bool Equals(RewardItemData tierData)
		{
			return false;
		}
	}
}
