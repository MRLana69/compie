using System;
using System.Collections;
using Kiloo.Common.Backend.PurchaseValidation;
using UI.Generic.Layout;
using UI.Screens.StoreScreenInternal;
using UnityEngine;

namespace UI.Popups
{
	public class StorePopup : UIPopup
	{
		[SerializeField]
		private UIPanel _basePanel;

		[SerializeField]
		private UILabel _header;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UIPanel _scrollViewPanel;

		[SerializeField]
		private StoreContainerSmall _containerPrefab;

		[SerializeField]
		private Layout _containerLayout;

		[SerializeField]
		private Layout _contentLayoutCoins;

		[SerializeField]
		private Layout _contentLayoutKeys;

		[SerializeField]
		private BoomBotBanner _boombotBanner;

		[SerializeField]
		private bool _shouldAnimate;

		[SerializeField]
		private AnimationCurve _scrollViewAnimationCurve;

		[SerializeField]
		private float _scrollViewAnimationHeight;

		[SerializeField]
		private float _scrollViewAnimationTime;

		[SerializeField]
		private float _scrollViewAnimationStartDelay;

		private int _baseBottomAnchor;

		private bool wasStoreDiscountActiveLastTime;

		private bool _subscribedToEvents;

		protected override float screenOffset => 0f;

		public override void BackButtonPressed()
		{
		}

		public override string GetFlurryName()
		{
			return null;
		}

		protected override void Init()
		{
		}

		private void SubscribeToEvents()
		{
		}

		private void UnsubscribeFromEvents()
		{
		}

		private void OnFirstPurchaseBonusBecameInactive()
		{
		}

		private void VerifyAndFixSubLayers()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void UpdateBoomBotBanner()
		{
		}

		private void CreatePurchases()
		{
		}

		private void RefreshPurchaseCells()
		{
		}

		private StoreContainerSmall CreatePurchaseEntry(Transform parent)
		{
			return null;
		}

		private void RemoveAllEntries()
		{
		}

		private IEnumerator PeekListAnimation(float distance, float duration, Action onComplete)
		{
			return null;
		}

		private void OnOnlineSettingsFinishedDownloading()
		{
		}

		private void OnProductRequestDone()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}
	}
}
