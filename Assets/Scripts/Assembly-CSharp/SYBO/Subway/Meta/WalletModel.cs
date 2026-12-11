using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class WalletModel : ModelBase
	{
		public const string FilePath = "wallet.json";

		[CompilerGenerated]
		private Action<Currency, int, RewardOrigin> m_OnCurrencyUpdated;

		[DataMember]
		public Dictionary<CurrencyType, ExpirableValue<int>> Currencies;

		[DataMember]
		public PendingLootboxes LootboxQueue;

		[DataMember]
		public Dictionary<CurrencyType, bool> CurrencyAllowedInRun;

		[DataMember]
		public Dictionary<string, int> LootBoxesOpened;

		[DataMember]
		public List<string> OwnedOnlyBuyOnceProducts;

		private bool _silenceEvents;

		public override string Identifier => null;

		public override string FileName => null;

		public event Action<Currency, int, RewardOrigin> OnCurrencyUpdated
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

		public bool OwnsProduct(string productId)
		{
			return false;
		}

		public void AddToOpenedLootBoxes(string lootBoxId)
		{
		}

		public int GetLootBoxesOpened(string lootBoxId)
		{
			return 0;
		}

		public void TransferFrom(RunSessionData runSession)
		{
		}

		public PendingLootboxItem PeekNextPendingLootBox()
		{
			return null;
		}

		public PendingLootboxItem DequeueLootBox()
		{
			return null;
		}

		public void AddPendingLootBox(string reward, RewardOrigin origin, bool addToFrontOfQueue = false)
		{
		}

		public void ClearLootBoxQueue()
		{
		}

		private void AddPendingLootBox(PendingLootboxItem lootBox)
		{
		}

		public void AddCurrency(CurrencyType type, int amount, RewardOrigin origin = RewardOrigin.Default, long expiration = 0L)
		{
		}

		public void RemoveCurrency(CurrencyType type)
		{
		}

		public void RemoveCurrency(Currency currencyValue)
		{
		}

		public void RemoveCurrency(Currency currencyValue, RewardOrigin origin)
		{
		}

		public void RemoveCurrency(CurrencyType type, int amount, RewardOrigin origin)
		{
		}

		public void RemoveCurrency(CurrencyType type, int amount)
		{
		}

		public int GetCurrency(CurrencyType type)
		{
			return 0;
		}

		public bool HasExpired(CurrencyType type)
		{
			return false;
		}

		public void SetCurrency(CurrencyType type, int value, long expirationValue = 0L)
		{
		}

		public bool HasCurrency(CurrencyType type)
		{
			return false;
		}

		public bool CanAfford(Currency currencyValue)
		{
			return false;
		}

		public bool CanAfford(CurrencyType currencyType, int amount)
		{
			return false;
		}

		public Currency GetMissingCurrency(Currency currencyValue)
		{
			return null;
		}

		public Currency GetMissingCurrency(CurrencyType currencyType, int amount)
		{
			return null;
		}

		private void NotifyCurrencyUpdated(CurrencyType currencyType, int delta, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		public void Clear()
		{
		}

		public void AddOwnedProduct(string productId)
		{
		}

		public void MarkCurrencyAsAllowedInRun(CurrencyType boosterType)
		{
		}
	}
}
