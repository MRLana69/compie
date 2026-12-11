using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class ScoreMultiplierManager
	{
		public const string MultiplierTypePermanent = "permanent_score_multiplier";

		public const string MultiplierTypeCrew = "crew_score_multiplier";

		public const string MultiplierTypeEquipped = "equipped_score_multiplier";

		public const string MultiplierTypeRun = "run_score_multiplier";

		private int _selectedCharacterMultiplier;

		private int _selectedBoardMultiplier;

		private int _multiplierBonusGainedSinceLastDisplay;

		private ScoreMultiplierType _multiplierBonusGainedSinceLastDisplayType;

		[CompilerGenerated]
		private Action m_OnScoreMultiplierUpdated;

		[CompilerGenerated]
		private Action<ScoreMultiplierType, int, Action> m_OnScoreMultiplierIncreased;

		public int CrewMultiplierCharactersSum { get; private set; }

		public int CrewMultiplierBoardsSum { get; private set; }

		public int CrewMultiplierTotal => 0;

		public int BaseMultiplier => 0;

		public int TemporaryBaseMultipliers => 0;

		public int BaseMultiplierSum => 0;

		public int MissionSetMultiplier { get; private set; }

		public int PurchasedModifierMultiplier { get; private set; }

		public int MaxMissionMultiplier => 0;

		public ItemScoreMultiplierMap CharacterMultipliers { get; private set; }

		public ItemScoreMultiplierMap BoardMultipliers { get; private set; }

		public event Action OnScoreMultiplierUpdated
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

		public event Action<ScoreMultiplierType, int, Action> OnScoreMultiplierIncreased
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

		public void NotifyScoreMultiplierIncreased(ScoreMultiplierType type = ScoreMultiplierType.PermanentMissionSetMultiplier, int increment = 1, Action callback = null)
		{
		}

		public void NotifyScoreMultiplierUpdated()
		{
		}

		public void Initialize()
		{
		}

		public void AddOrSetGainedMultiplier(int amount, ScoreMultiplierType type)
		{
		}

		public void GetAndResetTemporaryBonus(out int amount, out ScoreMultiplierType type)
		{
			amount = default;
			type = default;
		}

		public void ForceMultiplierRecalculate()
		{
		}

		private void OnPurchaseCompleted(ProductData product)
		{
		}

		private void HandleGameDataProcessed()
		{
		}

		private void HandleProfileLoaded(ProfileModel model)
		{
		}

		private void RecalculateAllMultipliers()
		{
		}

		private void HandleMissionSetUpdated()
		{
		}

		private void HandleSelectedBoardChanged(AvailableBoard obj)
		{
		}

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier obj)
		{
		}

		private void HandleCharacterAdded(CharacterOutfitIdentifier identifier, RewardOrigin origin)
		{
		}

		private void HandleBoardAdded(BoardUpgradeIdentifier identifier, RewardOrigin origin)
		{
		}

		public void RefreshAddedMultipliers()
		{
		}

		private void RecalculateMissionMultiplier()
		{
		}

		public IReadOnlyList<AddedScoreMultiplier> GetCharacterMultipliers(string characterId)
		{
			return null;
		}

		public int GetCharacterTotalMultiplierValue(string characterId)
		{
			return 0;
		}

		public int GetCharacterEventMultiplierValue(string characterId, string eventId)
		{
			return 0;
		}

		public IReadOnlyList<AddedScoreMultiplier> GetSelectedCharacterMultipliers()
		{
			return null;
		}

		public int GetSelectedCharacterMultiplier()
		{
			return 0;
		}

		public int GetItemTotalMultiplierValue(string itemId, TemporaryMultiplierType itemType)
		{
			return 0;
		}

		public IReadOnlyList<AddedScoreMultiplier> GetItemMultipliers(string itemId, TemporaryMultiplierType itemType)
		{
			return null;
		}

		public IReadOnlyList<AddedScoreMultiplier> GetBoardMultipliers(string boardId)
		{
			return null;
		}

		private int GetBoardTotalMultiplierValue(string boardId)
		{
			return 0;
		}

		public int GetBoardEventMultiplierValue(string boardId, string eventId)
		{
			return 0;
		}

		public IReadOnlyList<AddedScoreMultiplier> GetSelectedBoardMultipliers()
		{
			return null;
		}

		public int GetSelectedBoardMultiplier()
		{
			return 0;
		}

		public void AddEventScoreMultiplier(string eventId, TemporaryMultiplierData multiplierData)
		{
		}

		private void CalculateCrewMultiplier()
		{
		}

		public int GetCrewMultiplier(RewardItemData rewardItemData)
		{
			return 0;
		}

		public int GetCharacterCrewMultiplier(CharacterOutfitIdentifier identifier)
		{
			return 0;
		}

		public int GetBoardCrewMultiplier(BoardUpgradeIdentifier identifier)
		{
			return 0;
		}

		public void ClearContentMultipliers()
		{
		}

		public bool HasAnyBonusMultiplier()
		{
			return false;
		}

		public void AddCrewMultipliersFromItem(RewardItemData fromItem, List<RewardItemData> outData)
		{
		}
	}
}
