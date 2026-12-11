using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using AppRefresh;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;

namespace Data.Managers
{
	public static class CharacterManager
	{
		private static readonly CultureInfo DATETIME_CULTUREINFO;

		private static List<KeyValuePair<Characters.CharacterId, Characters.Model>> _characterList;

		[CompilerGenerated]
		private static Action<Characters.CharacterId, bool> m_characterUnlocked;

		[CompilerGenerated]
		private static Action<Characters.CharacterId> m_characterTokenCollected;

		[CompilerGenerated]
		private static Action<Characters.CharacterId, int> m_outfitUnlocked;

		public static event Action<Characters.CharacterId, bool> characterUnlocked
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

		public static event Action<Characters.CharacterId> characterTokenCollected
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

		public static event Action<Characters.CharacterId, int> outfitUnlocked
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

		public static void Init()
		{
		}

		private static void OnHasRefreshed(RefreshType type)
		{
		}

		public static int AmountOfUsefulTokens(Characters.CharacterId characterId)
		{
			return 0;
		}

		public static bool IsTokenUseful(Characters.CharacterId characterId, CelebrationReward currentReward = null, bool isDoubling = false)
		{
			return false;
		}

		public static void UnlockCharacter(Characters.CharacterId characterId, bool unlockedByRestore = false)
		{
		}

		private static void CheckResetTokensForUnlockedCharacters()
		{
		}

		public static void LockCharacter(Characters.CharacterId characterId)
		{
		}

		public static void CollectToken(Characters.CharacterId characterId, int amount)
		{
		}

		private static void HandleUnlockForToken(Characters.CharacterId characterId)
		{
		}

		public static bool IsCharacterOwned(Characters.CharacterId characterId)
		{
			return false;
		}

		public static bool IsCharacterOwned(Characters.CharacterId characterId, Characters.Model characterModel)
		{
			return false;
		}

		public static int GetCollectedTokens(Characters.CharacterId characterId)
		{
			return 0;
		}

		public static int GetOutfitIndex(Characters.CharacterId characterId)
		{
			return 0;
		}

		public static void SetOutfitSelectionIndex(Characters.CharacterId character, int outfitIndex)
		{
		}

		public static void UnlockOutfit(Characters.CharacterId character, int outfitIndex)
		{
		}

		public static bool IsOutfitUnlocked(Characters.CharacterId character, int outfitIndex)
		{
			return false;
		}

		public static bool HasCharacterBeenSeen(Characters.CharacterId characterId)
		{
			return false;
		}

		public static void MarkCharacterAsSeen(Characters.CharacterId characterId)
		{
		}

		private static DateTime DefaultExpirationDateForCharacter(Characters.CharacterId cId)
		{
			return default;
		}

		public static DateTime CharacterExpirationDate(Characters.CharacterId characterId)
		{
			return default;
		}

		public static DateTime CharacterStartAvailabilityDate(Characters.CharacterId characterId)
		{
			return default;
		}

		public static bool IsCharacterAvailable(Characters.CharacterId characterId)
		{
			return false;
		}

		public static TimeSpan CharacterExpirationTimespan(Characters.CharacterId characterId)
		{
			return default;
		}

		public static List<KeyValuePair<Characters.CharacterId, Characters.Model>> GetAvailableCharacters(bool forceRefresh = false)
		{
			return null;
		}

		private static List<KeyValuePair<Characters.CharacterId, Characters.Model>> GenerateAvailableCharacters()
		{
			return null;
		}
	}
}
