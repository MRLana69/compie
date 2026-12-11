using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class TrophyDataCollection
	{
		public TrophyData[] Sets;

		public TrophyData GetDataById(string id)
		{
			return null;
		}
	}
}
