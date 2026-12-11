using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using InApp;
using Info;
using SYBO.Subway.Info;
using UI;

public class PurchaseHandler
{
	public class SyboInGameCurrencyPurchaseEventArgs : EventArgs
	{
		public readonly long PurchaseId;

		public readonly string ItemTitleId;

		public readonly InAppItemModel.ItemType ItemType;

		public readonly long ItemBalanceAfter;

		public readonly long AmountReceived;

		public readonly ObtainableItemSource ItemSource;

		public readonly InGameCurrencyType InGameCurrencyType;

		public readonly long CurrencyBalanceAfter;

		public readonly long Price;

		public readonly long InstanceId;

		public readonly List<long> InstanceIds;

		public SyboInGameCurrencyPurchaseEventArgs(long purchaseId, string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long amountReceived, ObtainableItemSource itemSource, InGameCurrencyType inGameCurrencyType, long currencyBalanceAfter, long price, long instanceId)
		{
		}

		public SyboInGameCurrencyPurchaseEventArgs(long purchaseId, string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long amountReceived, ObtainableItemSource itemSource, InGameCurrencyType inGameCurrencyType, long currencyBalanceAfter, long price, List<long> instanceIds)
		{
		}
	}

	private BoardSelectButton _btnBuyItemWithInapp;

	private static PurchaseHandler _instance;

	[CompilerGenerated]
	private Action<UpgradeType, int> m_onUpgradePurchase;

	[CompilerGenerated]
	private Action<Characters.CharacterId, int> m_characterPurchased;

	[CompilerGenerated]
	private Action m_onFailedToPurchaseEventItemWithInapp;

	[CompilerGenerated]
	private EventHandler<SyboInGameCurrencyPurchaseEventArgs> m_OnIngameCurrencyPurchaseCompleted;

	public static PurchaseHandler Instance => null;

	public event Action<UpgradeType, int> onUpgradePurchase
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

	public event Action<Characters.CharacterId, int> characterPurchased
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

	private event Action onFailedToPurchaseEventItemWithInapp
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

	public event EventHandler<SyboInGameCurrencyPurchaseEventArgs> OnIngameCurrencyPurchaseCompleted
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

	public void TriggerOnFailedToPurchaseEventItemWithInapp()
	{
	}

	public void ResetOnFailedToPurchaseEventItemWithInapp()
	{
	}

	public void PurchaseCharacter(Characters.CharacterId characterId, int outfit, int priceOverride = -1)
	{
	}

	public void StartPurchaseCharacterWithInapp(Characters.CharacterId characterId)
	{
	}

	public void OnPurchaseCharacterWithInappSucceded(Characters.CharacterId characterId, string inappId)
	{
	}

	public void OnPurchaseCharacterWithInappFailed()
	{
	}

	private static void CheckForDebugFreePurchases(PurchaseData.UnlockType unlockType, int price)
	{
	}

	public void OnPurchaseBoardWithInappSucceded(string inappId, Boards.BoardId boardId)
	{
	}

	public void OnPurchaseBoardWithInappFailed()
	{
	}

	public void StartPurchaseBoardWithInapp(Boards.BoardId boardId, BoardSelectButton sender)
	{
	}

	public void PurchaseKeysIfNeeded(int amountToSaveMe)
	{
	}

	public void PurchaseHoverboard(Boards.BoardId boardId, BoardSelectButton sender)
	{
	}

	public void PurchaseHoverboard(Boards.BoardId boardId, Action onPurchaseSuccess = null, Action onPurchaseFailure = null)
	{
	}

	private static bool MakeHoverboardPurchase(Boards.BoardId boardId, Boards.Board boardData)
	{
		return false;
	}

	public void PurchaseHoverboardTheme(Boards.BoardId boardId, int themeIndex, BoardSelectButton sender)
	{
	}

	private static bool MakeHoverboardThemePurchase(Boards.BoardId boardId, HoverboardThemes.HoverboardTheme ht)
	{
		return false;
	}

	public void PurchaseUpgrade(UpgradeType type, IBuyButton sender)
	{
	}

	public void PurchaseUpgrade(UpgradeType upgradeType, Action onPurchaseSuccessful, Action onPurchaseFailure)
	{
	}

	public void PurchaseShopItem(IngameShopItems.IngameShopItemType shopItemType, int amount, int tier = 0, Action<List<long>> onPurchaseSuccessful = null, Action onPurchaseFailure = null)
	{
	}

	public void PurchaseSkipMission(int missionIndex, IBuyButton sender)
	{
	}

	public void PurchaseSkipMission(int missionIndex, Action onPurchaseSuccessful, Action onPurchaseFailure)
	{
	}

	private void RaiseSyboInGameCurrencyPurchaseEvent(string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long amountReceived, ObtainableItemSource itemSource, InGameCurrencyType inGameCurrencyType, long currencyBalanceAfter, long price)
	{
	}

	private void RaiseSyboInGameCurrencyPurchaseEvent(string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long amountReceived, ObtainableItemSource itemSource, InGameCurrencyType inGameCurrencyType, long currencyBalanceAfter, long price, long instanceId)
	{
	}

	private void RaiseSyboInGameCurrencyPurchaseMultiEvent(string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long amountReceived, ObtainableItemSource itemSource, InGameCurrencyType inGameCurrencyType, long currencyBalanceAfter, long price, List<long> instanceIds)
	{
	}

	private InGameCurrencyType GetIngameCurrencyTypeFromUnlockType(PurchaseData.UnlockType unlockType)
	{
		return InGameCurrencyType.None;
	}

	private long GetIngameCurrencyAmount(InGameCurrencyType unlockType)
	{
		return 0L;
	}
}
