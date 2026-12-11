using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class ShopData
	{
		[Required]
		public string ValuePacksGroupId;

		[Required]
		public ProductGroupData[] Groups;

		[Required]
		public ShopLayoutData[] ShopLayout;

		[Required]
		public ShopLayoutData[] OffersLayout;

		[Required]
		public BoostsData Boosts;

		[Required]
		public FreeStuffData FreeStuff;

		public Dictionary<string, ProductGroupData> GroupsMap;

		public void RegisterReferences()
		{
		}

		public void CollectGroups()
		{
		}

		public ProductGroupData GetProductGroup(string id)
		{
			return null;
		}

		public ProductGroupData[] GetProductGroups()
		{
			return null;
		}

		public ShopLayoutData[] GetShopLayout()
		{
			return null;
		}

		public ProductGroupData GetValuePacksProductsGroup()
		{
			return null;
		}

		public ShopLayoutData[] GetOffersLayout()
		{
			return null;
		}
	}
}
