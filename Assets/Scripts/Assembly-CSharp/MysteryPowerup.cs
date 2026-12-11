using System.Collections.Generic;
using Info;

public class MysteryPowerup
{
	private const float randomBoardDuration = 15f;

	private const int randomBoardWeight = 22;

	private const string randomBoardIconName = "icon_random_board";

	private static readonly Dictionary<UpgradeType, CharacterModifier> mysteryPowerupCharacterModifiers;

	private static readonly List<Boards.BoardId> excludedBoards;

	private static CharacterModifier SelectRandomCharacterModifier()
	{
		return null;
	}

	public static string GetRandomBoardIconName()
	{
		return null;
	}

	public static CharacterModifier GetRandomModifier()
	{
		return null;
	}

	public static List<Boards.BoardId> GetRandomBoardList()
	{
		return null;
	}

	public static float GetRandomHoverboardDuration()
	{
		return 0f;
	}
}
