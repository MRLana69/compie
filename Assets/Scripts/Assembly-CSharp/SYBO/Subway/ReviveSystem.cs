using SYBO.Common;
using SYBO.RunnerCore.Entities;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class ReviveSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private int _cleanupDistance;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private IntVariable _currentReviveCost;

		[SerializeField]
		private IntVariable _reviveWithAdsCount;

		[SerializeField]
		private EntityType _gateEntityType;

		[SerializeField]
		private StringsToEventChannels _bonusIdsToEventChannels;

		private BaseActiveReviveBonus _activeBonus;

		public int ReviveCost => 0;

		public bool HasMilestoneHint => false;

		public MilestoneProvider CurrentMilestoneProvider { get; private set; }

		public bool HasRevived { get; private set; }

		public BaseActiveReviveBonus ActiveBonus => null;

		public void Reset()
		{
		}

		public void OnRevivedWithCurrency()
		{
		}

		public int GetReviveCost(float runTime)
		{
			return 0;
		}

		private void IncreaseCost(bool isKeyRevive)
		{
		}

		public void OnRevivedWithAd()
		{
		}

		public void ClearArea(Vector3 characterPosition)
		{
		}

		public void ActivateReviveBonus()
		{
		}

		private void OnRevived()
		{
		}

		private bool IsAboveGateEntity()
		{
			return false;
		}

		public void SelectReviveHint()
		{
		}

		public BaseActiveReviveBonus CreateActiveBonus()
		{
			return null;
		}

		private RewardItemData[] GetMultipleReviveItems(string[] lootTableIds)
		{
			return null;
		}
	}
}
