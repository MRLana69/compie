using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Info;

public class CharacterNameEventManager : IEventManager
{
	public class LetterCollectedEventArgs : EventArgs
	{
		private char _characterCollected;

		public char CharacterCollected => '\0';

		public LetterCollectedEventArgs(char characterCollected)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	public const string ONLINE_SETTING_DESCRIPTION_FIRST_UNLOCK_CHARATER_NAME = "event_popup_description_first_unlock_character_name";

	public const string ONLINE_SETTING_DESCRIPTION_SECOND_UNLOCK_CHARACTER_NAME = "event_popup_description_second_unlock_character_name";

	public const string ONLINE_SETTING_DESCRIPTION_FIRST_SELECT_CHARACTER_NAME = "event_popup_description_first_select_character_name";

	public const string ONLINE_SETTING_DESCRIPTION_SECOND_SELECT_CHARACTER_NAME = "event_popup_description_second_select_character_name";

	public const int DEFAULT_VALUE_FOR_COLLECT = -1;

	public static readonly char[] FILTERED_CHARACTERS;

	private SSEventType _eventType;

	private long _eventID;

	private CharacterNameEventData _eventProgressData;

	private bool _hasAddedAdSystemInitialisationEventListener;

	private Characters.CharacterId?[][] normalCharacters;

	private Characters.CharacterId[] _limitedCharacters;

	private Characters.CharacterId?[][] _musicCharacters;

	private Characters.CharacterId?[][] _movieCharacters;

	private Characters.CharacterId?[][] _danceCharacters;

	private Dictionary<Characters.CharacterId, string> _musicWordCollection;

	private Dictionary<Characters.CharacterId, string> _movieWordCollection;

	private Dictionary<Characters.CharacterId, string> _danceWordCollection;

	private List<SSEventCategory> _supportedCategories;

	[CompilerGenerated]
	private static EventHandler<LetterCollectedEventArgs> m_OnLetterCollected;

	[CompilerGenerated]
	private static Action<Characters.CharacterId, int> m_OnCharacterSkippedWithKeys;

	[CompilerGenerated]
	private static Action<Characters.CharacterId> m_OnCharacterSkippedWithVideo;

	public static event EventHandler<LetterCollectedEventArgs> OnLetterCollected
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<Characters.CharacterId, int> OnCharacterSkippedWithKeys
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<Characters.CharacterId> OnCharacterSkippedWithVideo
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static CharacterNameEventManager Create(SSEventType eventType, long eventID)
	{
		return null;
	}

	private void Initialize(SSEventType eventType, long eventID)
	{
	}

	private void CheckIfDataIsValid()
	{
	}

	private CharacterNameEventData InitCharacterNameEventData()
	{
		return null;
	}

	public List<Characters.CharacterId> GetCharacterList()
	{
		return null;
	}

	public SSEventType GetEventType()
	{
		return SSEventType.None;
	}

	public long GetEventID()
	{
		return 0L;
	}

	public bool IsEventActive()
	{
		return false;
	}

	public T GetEventValue<T>(out bool found)
	{
		found = default;
		return default;
	}

	public void GetPopupTitle(out string firstLine, out string secondLine)
	{
		firstLine = null;
		secondLine = null;
	}

	public void GetPopupDescription(out string firstTitle, out string secondTitle)
	{
		firstTitle = null;
		secondTitle = null;
	}

	private string GetDescriptionTitleForCharacterNotOwned()
	{
		return null;
	}

	public void GetRibbonDescription(out string firstLine, out string secondLine, out string thirdLine)
	{
		firstLine = null;
		secondLine = null;
		thirdLine = null;
	}

	public void SaveProgress()
	{
	}

	private List<string> CreateNewCategoryWordsDict(List<Characters.CharacterId> charactersList)
	{
		return null;
	}

	private SSEventCategory GetEventCategoryFromOnlineSetting()
	{
		return SSEventCategory.None;
	}

	public SSEventCategory GetEventCategory()
	{
		return SSEventCategory.None;
	}

	private bool TryGetListNumberAndIndexInExtrasList(out int listNumber, out int indexInExtrasList)
	{
		listNumber = default;
		indexInExtrasList = default;
		return false;
	}

	private Characters.CharacterId?[][] GetCurrentCharacterCollection()
	{
		return null;
	}

	private List<Characters.CharacterId> CreateNewCharacterList()
	{
		return null;
	}

	public List<Characters.CharacterId> GetCharactersToDisplay()
	{
		return null;
	}

	private List<Characters.CharacterId> TrimEventCharactersList(List<Characters.CharacterId> allEventCharacters)
	{
		return null;
	}

	public int GetLastSelectedThemeForCharacterType(Characters.CharacterId charId)
	{
		return 0;
	}

	public bool IsShowingFirstElement()
	{
		return false;
	}

	public bool IsShowingLastElement()
	{
		return false;
	}

	public void SkipCurrentCharacter()
	{
	}

	public Characters.CharacterId? GetNextCharacterToDisplay()
	{
		return null;
	}

	public bool ShouldShowTheCompletedSign()
	{
		return false;
	}

	public bool IsAbleToSkip()
	{
		return false;
	}

	private bool HasLastCharacterBeenCompleted()
	{
		return false;
	}

	public bool ShouldSpawnLetters()
	{
		return false;
	}

	private void ResetCollectProgress()
	{
	}

	public char? NextLetterToSpawn()
	{
		return null;
	}

	public void NotifyLetterCollected(char collectedLetter)
	{
	}

	public int GetAmountOfCollectedLetters()
	{
		return 0;
	}

	public bool HasCompletedCollectionForSelectedCharacter()
	{
		return false;
	}

	public bool IsFirstCharacterSelected()
	{
		return false;
	}

	public bool IsLastCharacterSelected()
	{
		return false;
	}

	private string GetWordForCharacter(Characters.CharacterId characterId)
	{
		return null;
	}

	private char[] GetCharacterNameArray(Characters.CharacterId characterId)
	{
		return null;
	}

	private string GetCharacterDisplayName(Characters.CharacterId characterId)
	{
		return null;
	}

	private string FilterCharacterName(string characterName)
	{
		return null;
	}

	public void UnHookFromGameEvents()
	{
	}

	public int GetNumberOfKeysToSkip()
	{
		return 0;
	}

	public bool CanAffordToSkip()
	{
		return false;
	}

	public void UseKeysToSkip()
	{
	}

	public void LogWatchedAdToSkip()
	{
	}

	public bool SelectedCharacterMatchesFocusedCharacter()
	{
		return false;
	}
}
