using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class ItemSkinIdentifier : IItemSkinIdentifier
	{
		private static Dictionary<string, ItemSkinIdentifier> _cacheData;

		private const char StringSeparator = '.';

		public string ItemId { get; set; }

		public string SkinId { get; set; }

		public static ItemSkinIdentifier FromId(string id)
		{
			return null;
		}
	}
}
