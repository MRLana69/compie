using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	[DataContract]
	public class PromotionData
	{
		[JsonKey]
		[DataMember]
		public string ID;

		[IgnoreIfDefault]
		[DataMember]
		public int Priority;

		[IgnoreIfDefault]
		[DataMember]
		public int AdvertisedAddedValueAmount;

		[IgnoreIfDefault]
		[DataMember]
		public string LinkedEventId;

		[DataMember]
		[IgnoreIfDefault]
		public string LinkedChallengeId;

		[EnumAsString]
		[IgnoreIfDefault]
		[DataMember]
		public PromotionType PromotionType;

		[DataMember]
		public SalesData[] ProductSales;

		[DataMember]
		[IgnoreIfDefault]
		public MeMenuPromotionDisplayData MeMenuPromotionDisplayData;

		[IgnoreIfDefault]
		[DataMember]
		public HomeButtonPromotionDisplayData HomeButtonPromotionDisplayData;

		[IgnoreIfDefault]
		[DataMember]
		public PopupPromotionDisplayData PopupPromotionDisplayData;

		[DataMember]
		[IgnoreIfDefault]
		public List<ShopPromotionDisplayData> ShopPromotionDisplayData;

		[IgnoreIfDefault]
		[DataMember]
		public EndRunBannerDisplayData EndRunBannerDisplayData;

		[DataMember]
		[IgnoreIfDefault]
		public SharedPromotionDisplayData CommonDisplayData;

		[DataMember]
		public RequirementsCollection Requirements;

		private List<BasePromotionDisplayData> _allPromotionDisplays;

		public List<ProductData> ProductsData { get; set; }

		public ShopPromotionDisplayData GetShopDisplayDataBySubtype(PromotionShopWidgetType subtype)
		{
			return null;
		}

		public BasePromotionDisplayData GetDisplayOfType(DisplayInfoType displayInfoType)
		{
			return null;
		}

		public void ApplyDisplaysOverride()
		{
		}

		public void ImportVisuals(PromotionData otherPromotion)
		{
		}

		private void GatherAllPromotionDisplays()
		{
		}

		public List<RewardItemData> GetConsumablesFromPromoBundle()
		{
			return null;
		}

		public bool HasMixedContent()
		{
			return false;
		}

		public int GetPurchaseCapForProduct(ProductData productData)
		{
			return 0;
		}

		public SalesData FindSalesFromProductId(string productId)
		{
			return null;
		}

		public SalesData FindSalesFromResolvedProduct(ResolvedPromotionProduct product)
		{
			return null;
		}
	}
}
