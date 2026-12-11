using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public abstract class SkinnableItemData : ISkinnableItemData, IItemData
	{
		public abstract string ItemId { get; }

		public abstract RewardType ItemType { get; }

		public abstract int SkinCount { get; }

		public abstract ISkinData GetSkinData(int index);

		public bool ContainsSkinWithId(string id)
		{
			return false;
		}
	}
}
