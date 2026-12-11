using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public interface IItemData
	{
		string ItemId { get; }

		RewardType ItemType { get; }
	}
}
