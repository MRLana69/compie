using System;
using System.Collections.Generic;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ProductGroupData : IJsonKey
	{
		[JsonKey]
		public string Id;

		public string Name;

		public string Subtitle;

		[Required]
		public string[] ProductIds;

		private string _productIdsKey;

		public string JsonKey => null;

		public List<ProductData> Products => null;

		public bool ContainsProduct(ProductData product)
		{
			return false;
		}

		public ProductGroupData Clone()
		{
			return null;
		}
	}
}
