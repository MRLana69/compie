using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class AvailableBoard : ISkinnableItem, INonConsumableItem
	{
		private Dictionary<string, ProductData> _variationProducts;

		public BoardData Data { get; set; }

		public OwnedBoardEntry State { get; set; }

		public ItemAvailability Availability { get; set; }

		public ISkinnableItemData ItemData => null;

		public string ID => null;

		public bool IsOwned => false;

		public int SkinCount => 0;

		public void Initialize(ProductDataCollection productCollection)
		{
		}

		public string GetSkinId(int index)
		{
			return null;
		}

		public string[] GetActiveUpgrades()
		{
			return null;
		}

		public bool IsUpgradeOwned(string upgradeId)
		{
			return false;
		}

		public bool IsSkinOwned(string skinId)
		{
			return false;
		}

		public bool IsUpgradeOn(string upgradeId)
		{
			return false;
		}

		public bool HasUpgrade(string upgradeId)
		{
			return false;
		}

		public BoardVariationData GetVariationData(string variationId)
		{
			return null;
		}

		public List<HoverboardPower> GetSelectedPowers()
		{
			return null;
		}

		public ProductData GetProduct(string variationId)
		{
			return null;
		}

		public IReadOnlyCollection<ProductData> GetSkinProducts()
		{
			return null;
		}
	}
}
