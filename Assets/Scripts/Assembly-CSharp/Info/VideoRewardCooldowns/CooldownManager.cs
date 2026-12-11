namespace Info.VideoRewardCooldowns
{
	public class CooldownManager
	{
		private static CooldownManager _instance;

		private const string OS_KEY = "video_reward_cooldowns";

		private const char OS_ENTRY_SEPARATOR = ',';

		private const char OS_COMPONENT_SEPARATOR = ':';

		private const int INFINITE_CHARGES_VALUE = -1;

		private OnlineSettings _onlineSettings;

		private Cooldowns _cooldowns;

		private static CooldownManager instance => null;

		private void LoadAndParseFromOnlineSettings()
		{
		}

		private Cooldown Parse(string data)
		{
			return null;
		}

		private static bool HasCharge(Cooldown cd)
		{
			return false;
		}

		public static bool HasCharge(string id)
		{
			return false;
		}

		public static void Consume(string id)
		{
		}

		public static int GetChargesUsed(string id)
		{
			return 0;
		}
	}
}
