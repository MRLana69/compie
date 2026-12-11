using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class AchievementDataCollection
	{
		[Required]
		public AchievementData[] Achievements;

		public AchievementData GetData(string achievementType)
		{
			return null;
		}
	}
}
