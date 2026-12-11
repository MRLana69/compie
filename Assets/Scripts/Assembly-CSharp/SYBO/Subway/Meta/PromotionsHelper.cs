using System;
using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine.Events;

namespace SYBO.Subway.Meta
{
	public static class PromotionsHelper
	{
		private static Dictionary<string, DateTime> _promotionSessionData;

		public static UnityAction GetAction(PurchaseFlowController purchaseFlowController, BasePromotionDisplayData promotionDisplay, ScheduledPromotionData data, bool queuePopup = false)
		{
			return null;
		}

		public static UnityAction GetAction(PurchaseFlowController purchaseFlowController, CallToActionType callToActionType, ProductData productData, ScheduledPromotionData data, bool queuePopup = false)
		{
			return null;
		}

		private static UnityAction OpenMeMenu(CallToActionType type)
		{
			return null;
		}

		private static UnityAction OpenShop(CallToActionType type)
		{
			return null;
		}

		private static UnityAction OpenTabbedSlice(string viewConfigId, int index)
		{
			return null;
		}

		private static UnityAction OpenChallenges(ScheduledPromotionData data)
		{
			return null;
		}

		public static UnityAction OpenPopupCallAction(ScheduledPromotionData data, ProductData productData, bool queuePopup)
		{
			return null;
		}

		private static UnityAction InspectAction(ProductData productData, bool queuePopup)
		{
			return null;
		}

		private static UnityAction PurchaseOrViewCallAction(PromotionData promotionData, ProductData productData, PurchaseFlowController purchaseFlowController)
		{
			return null;
		}

		private static void OpenView(PromotionData promotionData, ProductData productData, bool queuePopup = false)
		{
		}

		private static bool ValidNavigationForItem(RewardItemData item)
		{
			return false;
		}

		public static PurchaseDisplayState GetButtonVisualState(BasePromotionDisplayData displayData, PromotionData data)
		{
			return PurchaseDisplayState.None;
		}

		public static PromotionEndRunBannerWidgetType GetEndRunBannerTypeByPromotionProduct(PromotionData data)
		{
			return PromotionEndRunBannerWidgetType.Default;
		}

		private static PromotionPopupType GetPromotionPopupTypeByPromotionProduct(PromotionData data)
		{
			return PromotionPopupType.Default;
		}

		public static bool ShouldShowThumbnails(PromotionData data)
		{
			return false;
		}

		private static StateInfo GetPromotionPopupStateInfo(ScheduledPromotionData data)
		{
			return null;
		}

		private static StateInfo GetInspectStateInfo(ProductData productData)
		{
			return null;
		}

		public static bool TryShowPromotionPopup()
		{
			return false;
		}

		public static bool TryShowPromotionPopup(string promotionId)
		{
			return false;
		}

		public static bool CanShowPromotionPopups()
		{
			return false;
		}

		private static bool CanShowPromotionPopup(ScheduledPromotionData scheduledPromotion)
		{
			return false;
		}

		private static bool CanShowPopup(PromotionData data)
		{
			return false;
		}

		private static bool IsMainMenuCooldownOverForPopup(PromotionData data)
		{
			return false;
		}

		private static DateTime GetMainPromotionTimestamp(PromotionData data)
		{
			return default;
		}

		private static void ResetCooldownForPopup(PopupPromotionDisplayData popup, PromotionData data)
		{
		}
	}
}
