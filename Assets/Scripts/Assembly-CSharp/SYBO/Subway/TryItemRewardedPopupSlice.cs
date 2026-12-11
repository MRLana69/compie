using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.AssetManagement;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class TryItemRewardedPopupSlice : RewardedPopupSlice<TryItemPopupData>
	{
		[SerializeField]
		private GameObject _loadingContent;

		[SerializeField]
		private GameObject _loadingAds;

		[SerializeField]
		private GameObject _contentRoot;

		[SerializeField]
		private GameObject _adsButton;

		[SerializeField]
		private GameObject _failedState;

		[SerializeField]
		private TextMeshProLocalized _headerLocale;

		[SerializeField]
		private TextMeshProLocalized _subHeaderLocale;

		[SerializeField]
		private TextMeshProLocalized _descriptionLocale;

		[SerializeField]
		private GameObject _purchaseRoot;

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private MeshPreviewController _previewController;

		private AbstractAssetLoaderGroup _assetLoader;

		private PurchaseFlowController _purchaseController;

		private bool _isPurchasePopup;

		private ProductData _reward;

		private MainCharacterSystem _mainCharacterSystem;

		private bool _waitingToStart;

		private float _waitingTimer;

		private bool _didAccept;

		protected override void InitializeRewardedPopup()
		{
		}

		private string GetDescriptionText()
		{
			return null;
		}

		private string GetSubHeaderText()
		{
			return null;
		}

		public void BuyTriedItem()
		{
		}

		private void OnPurchased()
		{
		}

		private void PreloadAssets()
		{
		}

		private void OnAssetsFailureInternal()
		{
		}

		private void OnAssetsLoadedInternal()
		{
		}

		private void OnCharacterLoadDone(bool obj)
		{
		}

		public override void HandleOnClosePopup()
		{
		}

		protected override void ClosePopup()
		{
		}

		private void Update()
		{
		}

		protected override void HandleOnWatchedAdSuccess()
		{
		}

		public override void Hide()
		{
		}
	}
}
