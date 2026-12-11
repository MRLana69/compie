using System;
using System.Collections.Generic;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TryItemPopupData : RewardedPopupData
	{
		public int MinRunsCooldown;

		public int MaxRunsCooldown;

		public TryItemPoolEntry[] AvailableProducts;

		[EnumAsString]
		public ExpirationType ItemExpirationType;

		public long ItemExpirationValue;

		public int GetRandomCooldown()
		{
			return 0;
		}

		public string GetNextProductId(List<string> lastOfferedProducts)
		{
			return null;
		}

		public string GetReferenceProductId(string productId)
		{
			return null;
		}
	}
}
