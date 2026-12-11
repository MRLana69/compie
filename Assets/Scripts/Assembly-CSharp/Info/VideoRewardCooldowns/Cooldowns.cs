using System.Collections.Generic;
using JetBrains.Annotations;

namespace Info.VideoRewardCooldowns
{
	public class Cooldowns
	{
		public const string HOVERBOARD_ID = "hoverboard";

		public const string COINS_ID = "coins";

		public const string SCORE_BOOSTER_ID = "score_booster";

		public const string HEADSTART_ID = "headstart";

		public const string DOUBLE_COINS_VIDEO_ID = "doublecoinsvideo";

		private Dictionary<string, Cooldown> _defaultCooldowns;

		public Dictionary<string, Cooldown> activeCooldowns;

		public void Add(Cooldown cooldown)
		{
		}

		[CanBeNull]
		public Cooldown Get(string id)
		{
			return null;
		}

		public string AsString()
		{
			return null;
		}
	}
}
