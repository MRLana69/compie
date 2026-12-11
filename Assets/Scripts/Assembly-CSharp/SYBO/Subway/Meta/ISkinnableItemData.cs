namespace SYBO.Subway.Meta
{
	public interface ISkinnableItemData : IItemData
	{
		int SkinCount { get; }

		ISkinData GetSkinData(int index);

		bool ContainsSkinWithId(string id);
	}
}
