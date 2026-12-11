using System.Collections.Generic;
using Info;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;

public static class MysteryBox
{
	public enum Type
	{
		Normal = 0,
		Super = 1,
		Mini = 2,
		Token = 3
	}

	public class LootTableEntry
	{
		public CelebrationRewardType itemType;

		public float weight;

		public int min;

		public int max;

		public UpgradeType upgradeType;

		public Multipliers multiplier;
	}

	public enum Multipliers
	{
		NotSet = 1,
		x2 = 2,
		x3 = 3,
		x4 = 4
	}

	public static readonly Characters.CharacterId[] TOKEN_REWARD_IDS;

	public static readonly Dictionary<Characters.CharacterId, int> characterTokenWeight;

	private static readonly LootTableEntry[][] _lootTables;

	public const int MYSTERY_BOX_JACKPOT_AMOUNT = 100000;

	public const int SUPER_MYSTERY_BOX_JACKPOT_AMOUNT = 300000;

	public const int DEFAULT_MEGA_JACKPOT_MYSTERYBOX = 900000;

	public const int DEFAULT_MEGA_JACKPOT_SUPER_MYSTERYBOX = 1500000;

	public const int MYSTERY_BOX_RARE_COINS_AMOUNT = 5000;

	public const int MYSTERY_BOX_SPECIAL_COINS_AMOUNT = 2500;

	public const int MYSTERY_BOX_SPECIAL_BOARDS_AMOUNT = 10;

	public const int SUPER_MYSTERY_BOX_RARE_COINS_AMOUNT = 50000;

	public const int SUPER_MYSTERY_BOX_SPECIAL_COINS_AMOUNT = 8000;

	public const int SUPER_MYSTERY_BOX_SPECIAL_BOARDS_AMOUNT = 20;

	public const int MINI_MYSTERY_BOX_COMMON_BOARDS_AMOUNT = 3;

	public const int MINI_MYSTERY_BOX_COMMON_COINS_AMOUNT = 200;

	public const int MINI_MYSTERY_BOX_RARE_KEYS_AMOUNT = 2;

	public const int TOKEN_MYSTERY_BOX_MIN_TOKEN_AMOUNT = 12;

	public const int TOKEN_MYSTERY_BOX_MAX_TOKEN_AMOUNT = 16;

	private static readonly CelebrationReward MYSTERYBOX_CONSOLATION_REWARD;

	private static readonly CelebrationReward SUPERMYSTERYBOX_CONSOLATION_REWARD;

	private static readonly CelebrationReward TOKENMYSTERYBOX_CONSOLATION_REWARD;

	static MysteryBox()
	{
	}

	public static void TestRolls(int numberOfRolls, Type mysteryBoxType = Type.Normal)
	{
	}

	public static CelebrationReward Roll(Type mysteryBoxType)
	{
		return null;
	}

	public static int GetMegaJackpotAmount(Type mysteryBoxType)
	{
		return 0;
	}

	public static LootTableEntry MakeRoll(Type mysteryBoxType)
	{
		return null;
	}

	private static Characters.CharacterId GetRandomCharacterTokenTypeUsingWeights(List<Characters.CharacterId> validCharacters)
	{
		return Characters.CharacterId.slick;
	}

	private static List<Trophies.Trophy> GetAvailableTrophyList(Type mysteryBoxType)
	{
		return null;
	}

	public static bool AreTokensAvailable()
	{
		return false;
	}

	private static List<Characters.CharacterId> GetAvailableTokens()
	{
		return null;
	}

	public static Multipliers GetMultiplierForReward(CelebrationReward rewardToMultiply)
	{
		return (Multipliers)0;
	}
}
