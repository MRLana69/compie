using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Data.PromotionProcessing;

namespace SYBO.Subway.Meta
{
	public static class DataProcessor
	{
		private static readonly SyboRandom Random;

		private static readonly DefaultPromotionStrategy DefaultPromotionStrategy;

		private static readonly RecurringPromotionStrategy RecurringPromotionStrategy;

		private static readonly RandomNotOwnedPromotionStrategy RandomNotOwnedPromotionStrategy;

		private static readonly RandomNotOwnedNestedPromotionStrategy RandomNotOwnedNestedPromotionStrategy;

		private static readonly RandomNotOnSalePromotionStrategy RandomNotOnSalePromotionStrategy;

		public static bool ProcessInProgress;

		public static void ProcessPreparedData()
		{
		}

		public static void ProcessData()
		{
		}

		private static void ProcessGameData(SubwayGameData gameData)
		{
		}

		private static void ProcessLiveEvents(SubwayGameData gameData)
		{
		}

		private static void ApplyLiveEvent(SubwayGameData gameData, LiveEventInstance eventInstance)
		{
		}

		private static void ApplyLootTableOverride(SubwayGameData gameData, LootTableOverride lootTableOverride)
		{
		}

		private static void ProcessPromotions(SubwayGameData gameData)
		{
		}

		private static void ProcessPromotions<T>(List<T> promotions, SubwayGameData gameData, List<SalesData> salesList, Dictionary<string, string> productPromotionMapping, List<ScheduledPromotionData> resolvedPromotions) where T : ScheduledPromotionData
		{
		}

		private static void UpdatePromotionStrategies(ProductDataCollection productDataCollection)
		{
		}

		private static void AddProductToGroup(ProductData productData, ProductGroupData group, ProductOrigin origin)
		{
		}

		private static void ProcessShopSales(SubwayGameData gameData, List<SalesData> salesList)
		{
		}

		private static void ApplyIndividualSale(ProductData productData, SalesData sale)
		{
		}

		private static IPromotionResolutionStrategy GetStrategy(PromotionType type)
		{
			return null;
		}
	}
}
