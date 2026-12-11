using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class FreeLootBoxShopWidget : LootBoxProductShopWidget
	{
		private const string CollectedKey = "ui.flow.collected";

		[SerializeField]
		private GameObject _adsContainer;

		[SerializeField]
		private SYBOButton _collectButton;

		[SerializeField]
		private GameObject _collectedCheckmark;

		[SerializeField]
		private TextMeshProLocalized _nameText;

		[SerializeField]
		private GameObject _timerRoot;

		[SerializeField]
		private AdsButtonWidget _adsButton;

		[SerializeField]
		private Animation _starsFX;

		[SerializeField]
		private GameObject _maskGroup;

		[SerializeField]
		private Animation _groupFX;

		[SerializeField]
		private Image _shiningStar;

		private TimeSpan _prevTimeLeft;

		protected override void Awake()
		{
		}

		protected override void RefreshWidget()
		{
		}

		private void UpdateFX()
		{
		}

		private void HandleCollectButtonClicked()
		{
		}

		protected override void HandlePurchaseCompleted(ProductData data)
		{
		}

		private void HandleOnAdWatched()
		{
		}

		private void Update()
		{
		}

		private void FormatTimeLeft()
		{
		}

		public override void CleanupElement()
		{
		}

		public override string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}
	}
}
