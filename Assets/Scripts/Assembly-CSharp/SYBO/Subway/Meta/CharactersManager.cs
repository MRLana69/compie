using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class CharactersManager
	{
		public const string CharactersProductGroupId = "characters";

		[CompilerGenerated]
		private Action<CharacterOutfitIdentifier> m_OnSelectedCharacterChanged;

		[CompilerGenerated]
		private Action<CharacterOutfitIdentifier, RewardOrigin> m_OnCharacterAdded;

		[CompilerGenerated]
		private Action<CharacterOutfitIdentifier, RewardOrigin> m_OnOutfitAdded;

		[CompilerGenerated]
		private Action m_OnAvailableCharactersRefreshed;

		private List<ProductData> _productsHelper;

		private List<AvailableCharacter> _availableCharacters;

		private bool _refreshNeeded;

		private Dictionary<string, AvailableCharacter> _characterCache;

		public CharacterOutfitIdentifier SelectedCharacter => default;

		public bool DebugAllCharactersVisible { get; set; }

		public event Action<CharacterOutfitIdentifier> OnSelectedCharacterChanged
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

		public event Action<CharacterOutfitIdentifier, RewardOrigin> OnCharacterAdded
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

		public event Action<CharacterOutfitIdentifier, RewardOrigin> OnOutfitAdded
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

		public event Action OnAvailableCharactersRefreshed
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

		public void Initialize()
		{
		}

		private void HandleOnProfileLoaded(ProfileModel model)
		{
		}

		private void HandleOnGameDataProcessed()
		{
		}

		private void HandleOnSeasonHuntRefreshed()
		{
		}

		private void InitializeCharacters()
		{
		}

		private void InitializeCharacterRoster()
		{
		}

		private void InitializeAvailableCharacters()
		{
		}

		private void AddAvailableCharacter(CharacterData characterData)
		{
		}

		public void SetRefreshNeeded()
		{
		}

		public void ForceRefreshAvailableCharacters()
		{
		}

		public void ForceRebuildAvailableCharacters()
		{
		}

		public void TryRefreshCharacters()
		{
		}

		private int SortByPriority(AvailableCharacter x, AvailableCharacter y)
		{
			return 0;
		}

		private void InsertCharacterByPriority(AvailableCharacter character)
		{
		}

		public List<AvailableCharacter> GetAvailableCharacters()
		{
			return null;
		}

		public AvailableCharacter GetCharacter(string id)
		{
			return null;
		}

		public CharacterOutfitIdentifier GetFirstAvailableCharacterIdentifier(string[] characters)
		{
			return default;
		}

		public AvailableCharacter GetSelectedCharacter()
		{
			return null;
		}

		public CharacterOutfitIdentifier GetHuntCharacterBundle(string characterId)
		{
			return default;
		}

		public string GetDefaultOutfit(string characterId)
		{
			return null;
		}

		public void SelectCharacter(CharacterOutfitIdentifier characterOutfitId)
		{
		}

		public void SelectCharacter(AvailableCharacter character)
		{
		}

		public void SelectDefaultCharacter()
		{
		}

		private CharacterOutfitIdentifier GetDefaultCharacter()
		{
			return default;
		}

		public void SelectCharacter(string character, string outfit)
		{
		}

		public bool IsAvailable(string characterId)
		{
			return false;
		}

		public bool IsAvailable(string characterId, string skinId)
		{
			return false;
		}

		private bool IsCharacterAvailableForPurchase(CharacterData characterData, out ItemAvailability availability)
		{
			availability = default;
			return false;
		}

		public bool IsSelected(string characterId, string outfitId)
		{
			return false;
		}

		public bool IsSpecialCharacter(string characterId, SpecialCharacterType specialCharacterType)
		{
			return false;
		}

		public SpecialCharacterType GetSpecialCharacterTypeFromCharacter(string characterId)
		{
			return SpecialCharacterType.None;
		}

		public bool IsSeasonHuntRewardCharacter(string characterId)
		{
			return false;
		}

		public bool IsSeasonHuntRewardCharacter(string characterId, string outfit)
		{
			return false;
		}

		public bool IsOwned(string id)
		{
			return false;
		}

		public bool IsOwned(CharacterOutfitIdentifier characterOutfitIdentifier)
		{
			return false;
		}

		public void TryCharacter(CharacterOutfitIdentifier characterOutfitId, RewardOrigin origin, ExpirationType expirationType, long expirationValue)
		{
		}

		public void AddCharacter(CharacterOutfitIdentifier characterOutfitId, RewardOrigin origin)
		{
		}

		private AvailableCharacter GetOrCreateAvailableCharacterInstance(string id)
		{
			return null;
		}

		private void AddInnerCharacter(CharacterOutfitIdentifier characterOutfitId, RewardOrigin origin, ExpirationType expirationType, long expirationValue)
		{
		}

		public bool AreAllRequiredTokensOwned()
		{
			return false;
		}

		private bool ShouldAutoSelectWhenAdded(string id, RewardOrigin origin)
		{
			return false;
		}

		public int GetRemainingRequiredTokens(CurrencyType tokenType)
		{
			return 0;
		}

		public CharacterOutfitIdentifier GetNextTokenUnlockableOutfit(CurrencyType tokenType, out int targetTokens)
		{
			targetTokens = default;
			return default;
		}

		public virtual void TryUnlockTokenCharacter(CurrencyType tokenType, Action<CharacterOutfitIdentifier> onCharacterAdded)
		{
		}

		public virtual CharacterOutfitIdentifier TryGetSpecialCharacter(SpecialCharacterType specialCharacterType, RewardOrigin origin)
		{
			return default;
		}

		public CharacterOutfitIdentifier GetSpecialCharacterIdentifier(SpecialCharacterType specialCharacterType)
		{
			return default;
		}

		public void AddCharacterNotification(string characterId, UINotificationType notificationType, DateTime expirationTime = default(DateTime))
		{
		}

		public void RemoveCharacterNotification(string characterId, UINotificationType notificationType)
		{
		}
	}
}
