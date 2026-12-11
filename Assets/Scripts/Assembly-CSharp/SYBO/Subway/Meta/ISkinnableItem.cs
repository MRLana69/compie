using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public interface ISkinnableItem : INonConsumableItem
	{
		ISkinnableItemData ItemData { get; }

		int SkinCount { get; }

		string GetSkinId(int index);

		bool IsSkinOwned(string skinId);

		IReadOnlyCollection<ProductData> GetSkinProducts();

		ProductData GetProduct(string skinId);
	}
}
