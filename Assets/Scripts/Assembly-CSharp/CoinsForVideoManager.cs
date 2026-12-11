public class CoinsForVideoManager
{
	private static CoinsForVideoManager _instance;

	private NotEnoughCoinsLootTableEntry[] _lootTable;

	private const string VIDEO_AVAIL_YES = "Yes";

	private const string BUTTON_NAME_VIDEO = "Video";

	private const string BUTTON_NO_COOLDOWN = "No Cooldown";

	private const string BUTTON_COOLDOWN = "Cooldown_{0}_watched";

	public static CoinsForVideoManager instance => null;

	private CoinsForVideoManager()
	{
	}

	public int GetRewardAmount()
	{
		return 0;
	}

	private void CreateLootTable()
	{
	}

	private NotEnoughCoinsLootTableEntry MakeRoll()
	{
		return null;
	}
}
