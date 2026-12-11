using System.Collections;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class PromotionPopup : Slice
	{
		[SerializeField]
		protected UITimeIndicator _timeIndicator;

		[SerializeField]
		protected TextMeshProLocalized _headlineText;

		[SerializeField]
		protected TextMeshProLocalized _descriptionText;

		[SerializeField]
		protected TextMeshProLocalized _additionalText;

		[SerializeField]
		protected RectTransform _saleLabelRoot;

		[SerializeField]
		protected TextMeshProLocalized _saleText;

		[SerializeField]
		private Transform _bannerRoot;

		[SerializeField]
		private PromotionPopupBanner[] _availableBanners;

		[SerializeField]
		protected PromotionColorSchemaReceiver _colorSchemaReceiver;

		[SerializeField]
		protected SYBOButton _purchaseButton;

		[SerializeField]
		protected bool _debug;

		protected ScheduledPromotionData _scheduledPromotionData;

		protected PromotionData _promotionData;

		protected PopupPromotionDisplayData _promotionDisplayData;

		protected SharedPromotionDisplayData _commonDisplayData;

		protected PurchaseFlowController _purchaseFlowController;

		protected RewardViewSystem _rewardViewSystem;

		private TimeSlotStatus _timeSlotStatus;

		public override void PrepareShow()
		{
		}

		protected virtual void ApplyStateInfo(ProductPromotionStateInfo stateInfo)
		{
		}

		protected virtual void ApplyColorSchema()
		{
		}

		protected virtual void Refresh()
		{
		}

		public override void UpdateSlice()
		{
		}

		protected virtual void SetTexts()
		{
		}

		protected virtual bool ShouldShowAddedValueLabel()
		{
			return false;
		}

		protected virtual void SetBanner()
		{
		}

		protected void ShowBanner(PromotionPopupBanner banner)
		{
		}

		protected static void SetText(TextMeshProLocalized textDisplay, string localizationKey)
		{
		}

		protected void CloseView()
		{
		}

		protected void SetSpriteBasedOnUrl(Image image, string url)
		{
		}

		private IEnumerator SetSpriteBasedOnUrlParallel(Image image, string url)
		{
			return null;
		}

		public static void SetImageColor(Image image, string colorRGB)
		{
		}
	}
}
