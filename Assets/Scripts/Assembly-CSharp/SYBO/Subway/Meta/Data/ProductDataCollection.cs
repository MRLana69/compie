using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class ProductDataCollection
	{
		[Required]
		public Dictionary<string, ProductData> Products;

		[Required]
		public Dictionary<string, ProductModifier> Modifiers;

		public Dictionary<string, CurrencyPackVisualsCollection> CurrencyPackVisuals;

		public void RegisterReferences()
		{
		}

		private Dictionary<string, ProductData> GetProducts()
		{
			return null;
		}

		public ProductData GetProduct(string id)
		{
			return null;
		}

		public void AddProductsData(ProductData[] products)
		{
		}

		public void CleanSalesInfo()
		{
		}
	}
}
