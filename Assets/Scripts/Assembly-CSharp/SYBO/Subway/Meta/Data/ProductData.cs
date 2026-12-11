using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ProductData : IJsonKey
	{
		[DataMember]
		[JsonKey]
		public string Id;

		[Required]
		[DataMember]
		[EnumAsString]
		public ProductType ProductType;

		[DataMember]
		public string Name;

		[DataMember]
		public string Description;

		[DataMember]
		public string Icon;

		[DataMember]
		public bool IsDynamic;

		[ProductCostValidator]
		[DataMember]
		public Currency Cost;

		[ProductCostValidator]
		[DataMember]
		public Currency AlternativeCost;

		[DataMember]
		public bool CanOnlyBeBoughtOnce;

		[DataMember]
		public int ReferenceIAPCost;

		[DataMember]
		public int ReferenceIAPTier;

		[ProductItemsValidator]
		[DataMember]
		[Required]
		public List<RewardItemData> Items;

		public string JsonKey => null;

		public ProductSalesInfo ProductSalesInfo { get; set; }

		public ProductOrigin Origin { get; set; }

		public void OverwriteProductContent(ProductData otherProduct)
		{
		}

		public LootBoxData GetAssociatedLootBox()
		{
			return null;
		}

		public List<RewardItemData> GetConsumablesInBundle()
		{
			return null;
		}

		public bool ContainsNonConsumable()
		{
			return false;
		}

		public bool IsConsumableType()
		{
			return false;
		}

		public bool IsBuyableWithoutAds()
		{
			return false;
		}

		public bool IsBuyableWithAds()
		{
			return false;
		}

		public bool IsBuyableWith(CurrencyType currencyType)
		{
			return false;
		}

		public int GetMainQuantity()
		{
			return 0;
		}

		public RewardItemData GetMainItem()
		{
			return null;
		}

		public bool IsFree()
		{
			return false;
		}

		public bool IsCharacterTokenPack()
		{
			return false;
		}

		public bool ContainsItemOfType(RewardType type)
		{
			return false;
		}

		public bool ContainsCurrencyOfType(CurrencyType currencyType)
		{
			return false;
		}

		public bool ContainsItem(RewardItemData item)
		{
			return false;
		}

		private bool MatchesProductType(RewardType rewardType)
		{
			return false;
		}

		public AdPlacementOptionsId GetAdPlacement()
		{
			return null;
		}

		public virtual bool MatchesSale(SalesData salesData)
		{
			return false;
		}
	}
}
