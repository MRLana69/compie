using System.Collections.Generic;
using SYBO.Subway.Info;

public class CharacterNameEventData
{
	public Characters.CharacterId currentCharacter;

	public int collectedLetterIndex;

	public int skippedCharacters;

	public bool wasLastCharacterCompleted;

	public int completedCharacters;

	public List<Characters.CharacterId> charactersList;

	public List<string> categoryWordsList;

	public long eventID;

	public SSEventCategory eventCategory;

	public CharacterNameEventData(List<Characters.CharacterId> charactersList, List<string> categoryWordsList, SSEventCategory eventCategory, Characters.CharacterId currentCharacter, int collectedLetterIndex, int completedCharacters, int skippedCharacters, bool wasLastCharacterCompleted, long eventID)
	{
	}

	public CharacterNameEventData()
	{
	}
}
