using System.Collections.Generic;
using Kiloo.Common.Backend.Cloud;

namespace Cloud.Internal
{
	public class UserData
	{
		public const string MULTIPLIER_KEY = "multiplier";

		public const string HIGHSCORE_KEY = "highscore";

		public const string KEYS_KEY = "keys";

		public const string UPGRADES_KEY = "upgrades";

		public const string AWARDS_KEY = "awards";

		public const string CHARACTERS_KEY = "characters";

		public const string BOARD_KEY = "board";

		public const string OUTFITS_KEY = "outfits";

		public const string BOARDTHEMES_KEY = "boardThemes";

		public int multiplier;

		public int highScore;

		public int keys;

		public int upgradeTiers;

		public int characters;

		public int outfits;

		public int boards;

		public int boardThemes;

		public float awardsPercentage;

		public UserData(ICloudUserData data)
		{
		}

		public bool StrictlyBetterThan(UserData other)
		{
			return false;
		}

		private void LoadUserData(Dictionary<string, string> data)
		{
		}

		public string AsString()
		{
			return null;
		}

		private static string GetEntry(Dictionary<string, string> dict, string key)
		{
			return null;
		}
	}
}
