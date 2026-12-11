using SYBO.Subway.Info;

public static class CharacterStickerManager
{
	public static bool ShouldShowCharacterThemesStickerFlow()
	{
		return false;
	}

	public static bool IsAnyCharacterWithFreeTheme()
	{
		return false;
	}

	public static bool HasCharacterFreeTheme(Characters.CharacterId id)
	{
		return false;
	}

	public static bool HasCharacterNewTheme(Characters.CharacterId id)
	{
		return false;
	}

	public static int GetNumberOfNewCharactersOrThemes()
	{
		return 0;
	}

	public static bool HasThemeBeenSeenForCharacter(Characters.CharacterId id, int index)
	{
		return false;
	}

	public static bool IsThemeUnlockedForCharacter(Characters.CharacterId id, int index)
	{
		return false;
	}

	public static bool HasCharacterBeenSeen(Characters.CharacterId id)
	{
		return false;
	}

	public static bool IsCharacterUnlocked(Characters.CharacterId id)
	{
		return false;
	}

	private static bool IsLimitedCharacter(Characters.CharacterId characterId)
	{
		return false;
	}

	public static bool IsCharacterUnlocked(Characters.CharacterId id, Characters.Model model)
	{
		return false;
	}
}
