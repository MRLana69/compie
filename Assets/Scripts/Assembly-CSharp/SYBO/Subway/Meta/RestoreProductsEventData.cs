using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RestoreProductsEventData
	{
		public bool WasCoinDoublerRestored { get; private set; }

		public int RestoredBoardCount { get; private set; }

		public int RestoredCharacterCount { get; private set; }

		public List<ProductData> RestoredProducts { get; set; }

		public void AddRestoredProduct(ProductData product)
		{
		}
	}
}
