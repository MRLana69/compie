public class Achievements
{
	public const int ACHIEVEMENT_COUNT = 41;

	private string[] _achievementIds;

	private Mission[] _achievementArray;

	private static Achievements _instance;

	public string[] achievementIds => null;

	public Mission[] achievementArray => null;

	public static Achievements Instance => null;

	public int GetNumberOfHoverboardsUsed()
	{
		return 0;
	}

	public int GetAchievementIndexInArray(MissionType type)
	{
		return 0;
	}
}
