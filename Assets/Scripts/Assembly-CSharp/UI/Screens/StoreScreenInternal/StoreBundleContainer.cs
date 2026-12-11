using System;
using Info;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class StoreBundleContainer : MonoBehaviour
	{
		public enum EventCellButtonAction
		{
			RedirectToScreen = 0,
			OpenPopup = 1,
			Buy = 2
		}

		[SerializeField]
		private bool _wideCell;

		[SerializeField]
		private UISprite _fill;

		[SerializeField]
		private VerticalLayout _rightLayout;

		[SerializeField]
		private UILabel _titleText;

		[SerializeField]
		private UILabel _descriptionText;

		[SerializeField]
		private UITexture _texture;

		[SerializeField]
		private UISprite _bannerSprite;

		[SerializeField]
		private UILabel _bannerLabel;

		[SerializeField]
		private HorizontalLayout _bannerLayout;

		[SerializeField]
		private RenderTextureObject _starObject;

		[SerializeField]
		private UIButtonOverlayOff _buyButton;

		[SerializeField]
		private Layout _buyButtonLayout;

		[SerializeField]
		private UILabel _buyButtonLabel;

		[SerializeField]
		private UISprite _buyButtonPriceIcon;

		[SerializeField]
		private FitSpriteToWidget _buyButtonPriceIconFitter;

		[SerializeField]
		private UISprite _buyButtonCheckedSprite;

		[SerializeField]
		private UILabel _timerTextLabel;

		[SerializeField]
		private AlignTimer _alignTimer;

		private StoreEventContainerPayload _payload;

		private PurchaseData.UnlockType _priceType;

		private string _purchaseID;

		private bool _isBundleOwned;

		private bool _subscribed;

		private DuoPromotion _duoPromotion;

		public Action<StoreBundleContainer> onContainerUpdate;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Setup(StoreEventContainerPayload payload)
		{
		}

		private string GetPriceTypeIconName(PurchaseData.UnlockType type)
		{
			return null;
		}

		private bool IsBundleContentOwned()
		{
			return false;
		}

		private void UpdateButton()
		{
		}

		private void SetupModel()
		{
		}

		public void SetTimeRemaining(TimeSpan ts)
		{
		}

		private void Update()
		{
		}

		[UsedImplicitly]
		public void OnButtonClicked()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}
	}
}
