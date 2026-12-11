using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using InAppPurchase;
using Info;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Info;
using UnityEngine;

namespace InApp
{
	public class InAppManager : MonoBehaviour, IInAppManager
	{
		public delegate void OnProductRequestDone();

		public delegate void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult);

		public delegate void OnPurchaseFailure(string productId, PurchaseResult result);

		public delegate void OnPurchaseCanceled(string productId, PurchaseResult result);

		public delegate void OnPurchaseItemNotAvailable(string productId, PurchaseResult result);

		public delegate void OnInitializeFinished(bool success);

		public delegate void OnItemRestored(string productId);

		public delegate void OnItemRestoreFinished(RestoreFinishedResult result);

		public delegate void OnItemRefunded(string productId);

		public delegate void OnValidatedItemRestored();

		private const string ONLINESETTINGS_IAP_VALIDATION_URL_KEY = "iap_validation_url";

		private const string DEFAULT_IAP_VALIDATION_URL = "https://purchasevalidation.kiloo-games.com/";

		private const string ONLINESETTINGS_IAP_VALIDATION_ENABLED = "iap_validation_enabled";

		private const string ONLINESETTINGS_DISCOUNT_END_TIME_KEY = "discount_end_time";

		private const double DEFAULT_DISCOUNT_END_TIME = 0.0;

		private const bool DEFAULT_IAP_VALIDATION_ENABLED = true;

		private const string ONLINESETTINGS_DISCOUNT_SPECIAL_SALE_WINTER_HOLIDAY_ACTIVE = "winter_holiday_sale_active";

		private const string ONLINESETTINGS_DISCOUNT_SPECIAL_SALE_NEW_YEAR_ACTIVE = "new_year_sale_active";

		private const string ONLINESETTINGS_DISCOUNT_SPECIAL_SALE_BLACK_FRIDAY = "black_friday_sale_active";

		private const bool DEFAULT_DISCOUNT_SPECIAL_SALE_ACTIVE = false;

		private static readonly Dictionary<string, int> _debugDiscount;

		private static InAppManager _instance;

		private static PurchaseHandler _purchaseHandler;

		private string _itemRequested;

		private bool _productRequestSucceeded;

		private static bool _isRestoredManually;

		private const string GAME_OBJECT_NAME = "InAppManager";

		private InAppManagerPopupData _popupData;

		[NonSerialized]
		public AudioClip purchaseSuccessSound;

		private IPurchaseValidationServer _purchaseValidationServer;

		private IPurchaseValidationServer _simulatedPurchaseValidationServer;

		private static bool _hasSuccessfullyInitialized;

		private static bool _applicationIsQuiting;

		private bool _isQueryingProductInfo;

		private static readonly int[] SEGMENT_78S9H5S6D78;

		private static readonly int[] SEGMENT_8865FHJ76FG;

		private static readonly int[] SEGMENT_8907SDFGF56;

		private static readonly int[] SEGMENT_0A8ASDF7EWF;

		private static readonly int[] SEGMENT_5S678DF5G6S;

		private static string[] _mostPopularStickerProductIds;

		private const string ONLINESETTINGS_MOST_POPULAR_STICKER_PRODUCT_ID_WITHOUT_PREFIX = "most_popular_sticker_product_id_without_prefix";

		private static readonly string[] MOST_POPULAR_STICKER_DEFAULT_PRODUCT_ID_WITHOUT_PREFIX;

		[CompilerGenerated]
		private OnProductRequestDone m_onProductRequestDone;

		[CompilerGenerated]
		private OnPurchaseSuccess m_onPurchaseSuccess;

		[CompilerGenerated]
		private OnPurchaseFailure m_onPurchaseFailure;

		[CompilerGenerated]
		private OnPurchaseCanceled m_onPurchaseCanceled;

		[CompilerGenerated]
		private OnPurchaseItemNotAvailable m_onPurchaseItemNotAvailable;

		[CompilerGenerated]
		private OnItemRestored m_onItemRestored;

		[CompilerGenerated]
		private OnValidatedItemRestored m_onValidatedItemRestored;

		[CompilerGenerated]
		private OnItemRefunded m_onItemRefunded;

		[CompilerGenerated]
		private OnItemRestoreFinished m_onItemRestoreFinished;

		[CompilerGenerated]
		private static OnInitializeFinished m_onInitializeFinished;

		public string itemRequested => null;

		public static bool isInitialized => false;

		[NotNull]
		public static InAppManager instance => null;

		public static bool IsAnyDiscountAvailable => false;

		public static bool IsDoubleCoinsDiscountActive => false;

		public static bool IsAnyCurrencyDiscountActive => false;

		public static bool IsSpecialSaleActive => false;

		public static bool IsWinterHolidaySpecialSaleActive => false;

		public static bool IsNewYearSpecialSaleActive => false;

		public static bool IsBlackFridaySpecialSaleActive => false;

		public event OnProductRequestDone onProductRequestDone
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

		public event OnPurchaseSuccess onPurchaseSuccess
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

		public event OnPurchaseFailure onPurchaseFailure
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

		public event OnPurchaseCanceled onPurchaseCanceled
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

		public event OnPurchaseItemNotAvailable onPurchaseItemNotAvailable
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

		public event OnItemRestored onItemRestored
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

		public event OnValidatedItemRestored onValidatedItemRestored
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

		public event OnItemRefunded onItemRefunded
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

		public event OnItemRestoreFinished onItemRestoreFinished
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

		public static event OnInitializeFinished onInitializeFinished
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

		private InAppManager()
		{
		}

		public static void Init()
		{
		}

		private void Awake()
		{
		}

		[UsedImplicitly]
		private void OnApplicationQuit()
		{
		}

		public void RequestIAPInfo()
		{
		}

		public void StartPurchase(string productId)
		{
		}

		public bool RestoreNonConsumablePurchases(string[] productIds, bool calledManually = true)
		{
			return false;
		}

		public bool ProductRequestSucceeded()
		{
			return false;
		}

		public void InitFinishedCallback(bool success)
		{
		}

		public string getInAppAPIKey()
		{
			return null;
		}

		private void AddSegment(StringBuilder sb, int[] section)
		{
		}

		public IsIAPConsumableValue IsProductConsumable(string productID)
		{
			return IsIAPConsumableValue.Consumable;
		}

		public void ProductInfoRequestCallback(bool success, ProductRequestResultInfo[] productInfo)
		{
		}

		public void PurchaseRequestCallback(string productId, string transactionId, string transactionIdBase64, string cookie, PurchaseResult result, IPurchaseValidationResult validationResult)
		{
		}

		public void ItemRestoredCallback(string productId, string transactionId, string cookie)
		{
		}

		private void InvokeRestoreEvents(string productId)
		{
		}

		public void CheckedItemRestoredCallback(string productId, string transactionId, string cookie, IPurchaseValidationResult validationResult)
		{
		}

		public void ItemRefundedCallback(string productid, string transactionid, string cookie, IPurchaseValidationResult validationResult)
		{
		}

		public void RestoreRequestFinishedCallback(RestoreFinishedResult result)
		{
		}

		private void PurchaseRestored(string productId)
		{
		}

		private bool IsBoardBundleUnlocked(string bundleId)
		{
			return false;
		}

		private InAppItemModel.BundleItem GetBoardItemFromBundleId(string bundleId)
		{
			return null;
		}

		private void PurchaseItemUnavailable(string productId)
		{
		}

		private void PurchaseCanceled(string productId)
		{
		}

		private void PurchaseFailed(string productId)
		{
		}

		private void PayoutInAppPurchase(string productId)
		{
		}

		public int GetItemPayoutAmount(string productId, string onlineSettingsDiscountId = null)
		{
			return 0;
		}

		private void PlayPurchaseSucessSound()
		{
		}

		private void LimitedCharacterPurchaseSuccesful(string itemId, bool unlockedByRestore)
		{
		}

		private void LimitedBoardPurchaseSuccesful(string itemId, bool unlockedByRestore)
		{
		}

		private void TriggerFailForPurchaseHandler()
		{
		}

		public void NativePurchaseFinished(bool success)
		{
		}

		public void NativePurchaseErrorForReviveWithKeys()
		{
		}

		public void NativePurchaseCancelled()
		{
		}

		public void NativePurchaseFail()
		{
		}

		public void BuyExpiredLimitedCharacter(string inappId, string characterName, PurchaseHandler sender)
		{
		}

		public void BuyExpiredLimitedBoard(string inappId, PurchaseHandler sender)
		{
		}

		private void DeliverBundle(string bundleId, bool unlockedByRestore)
		{
		}

		private void ShowSlideInForBoard(Boards.BoardId boardId)
		{
		}

		private void ShowSlideInForCharacter(Characters.CharacterId characterId)
		{
		}

		public void SuggestInAppPopup(int cost, string senderName, InAppItemModel.ItemType type)
		{
		}

		private static bool IsDiscountActive(string onlineSettingsId)
		{
			return false;
		}

		public static int GetDiscountValue(string onlineSettingsId, int defaultValue)
		{
			return 0;
		}

		public static Dictionary<string, InAppItemModel> GetActiveInAppOffers()
		{
			return null;
		}

		public static double GetDiscountEndTime()
		{
			return 0.0;
		}

		private string GetContactingStoreOverlayText()
		{
			return null;
		}

		public static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		public static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		public static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		public InAppManagerPopupData GetPopupData()
		{
			return null;
		}

		public void SetPopupData(InAppManagerPopupData popupData)
		{
		}

		private void UpdateLastPurchasedBundle(string productId)
		{
		}

		public static bool TryAddTransactionToHistory(string orderId, string itemId)
		{
			return false;
		}

		public static bool RemoveTransactionFromHistory(string orderId)
		{
			return false;
		}

		public static bool HasTransactionHistoryItemId(string itemId)
		{
			return false;
		}

		public static bool IsTransactionInHistory(string orderId)
		{
			return false;
		}

		public static void PrintAllInappHistory()
		{
		}

		public static bool ShouldShowMostPopular(InAppItemModel itemModel)
		{
			return false;
		}

		private static void RefreshMostPopularProductIds()
		{
		}

		private static string[] GetMostPopularProductIdsWithoutPrefix()
		{
			return null;
		}
	}
}
