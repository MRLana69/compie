using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class UIItemVisualsSystem : ScriptableObjectSystem
	{
		private const string MenuItem = "UIItemVisualsSystem";

		[SerializeField]
		private List<LootboxVisuals> _lootBoxVisuals;

		[SerializeField]
		private List<BaseCurrencyVisuals> _currencyVisuals;

		[SerializeField]
		private List<Sprite> _achievementTierIcons;

		[SerializeField]
		private List<TrophyVisuals> _trophyVisuals;

		[SerializeField]
		private List<ScoreMultiplierItemVisual> _scoreMultiplierVisuals;

		[SerializeField]
		private List<Sprite> _backgrounds;

		[SerializeField]
		private GameObject _seasonTokenRewardContainer;

		[SerializeField]
		private List<AddressableRewardVisuals> _rewardVisuals;

		[SerializeField]
		private Sprite _defaultTokensIcon;

		[SerializeField]
		private Sprite _defaultTrophiesIcon;

		[CompilerGenerated]
		private Action<CurrencyType> m_OnCurrencyVisualsRefreshed;

		[CompilerGenerated]
		private Action<ScoreMultiplierType> m_OnScoreMultiplierVisualsRefreshed;

		[CompilerGenerated]
		private Action<RewardType> m_OnRewardVisualsRefreshed;

		public event Action<CurrencyType> OnCurrencyVisualsRefreshed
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

		public event Action<ScoreMultiplierType> OnScoreMultiplierVisualsRefreshed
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

		public event Action<RewardType> OnRewardVisualsRefreshed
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

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		private void OnGameDataProcessed()
		{
		}

		private void HandleCurrencyVisualsRefreshed(CurrencyType currencyType)
		{
		}

		private void HandleScoreMultiplierRefreshed(ScoreMultiplierType multiplierType)
		{
		}

		public Sprite GetScoreMultiplierIcon(ScoreMultiplierType type)
		{
			return null;
		}

		public GameObject GetScoreMultiplierMenuModel(string id)
		{
			return null;
		}

		public GameObject GetScoreMultiplierMenuModel(ScoreMultiplierType type)
		{
			return null;
		}

		private void HandleRewardVisualsRefreshed(RewardType rewardType)
		{
		}

		public Sprite GetBackground(string name)
		{
			return null;
		}

		public Sprite GetLootBoxIcon(string lootBoxVisualId)
		{
			return null;
		}

		public GameObject GetLootBoxMenuModel(string lootBoxVisualId)
		{
			return null;
		}

		public GameObject GetSeasonTokenMenuModel()
		{
			return null;
		}

		public GameObject GetTrophyModel(string lootBoxTrophyID)
		{
			return null;
		}

		public Sprite GetCurrencyIcon(CurrencyType currencyType)
		{
			return null;
		}

		public Sprite GetCurrencyPackIcon(CurrencyType currencyType, int value)
		{
			return null;
		}

		public GameObject GetCurrencyPackMenuModel(CurrencyType currencyType, int value)
		{
			return null;
		}

		public LootboxVisuals GetLootboxVisuals(string lootboxVisualId)
		{
			return null;
		}

		public Sprite GetGenericLootableEntry(LootTableEntryType lootableEntryType)
		{
			return null;
		}

		public BaseCurrencyVisuals GetCurrencyVisuals(CurrencyType currencyType)
		{
			return null;
		}

		public Sprite GetAchievementTierIcon(int achievementTier)
		{
			return null;
		}

		public Sprite GetTrophyIcon(string trophyTarget)
		{
			return null;
		}

		public Sprite GetRewardIcon(RewardType type)
		{
			return null;
		}

		public GameObject GetRewardModel(RewardType type)
		{
			return null;
		}
	}
}
