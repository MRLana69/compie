using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class SkinnableItemActionButton : MultiStateButton<string>
	{
		[Serializable]
		private class NonConsumableItemActionButtonState : MultiButtonState
		{
		}

		private const string FreePurchaseKey = "ui.store.free";

		[SerializeField]
		protected GameObject _containerRoot;

		[SerializeField]
		private NonConsumableItemActionButtonState[] _buttonStates;

		[SerializeField]
		private BreadcrumbNotificationNode _buttonNotification;

		[SerializeField]
		private PriceDisplay _purchaseButtonPrice;

		private PurchaseFlowController _purchaseFlowController;

		protected SYBOButton _bundleOfferButton;

		protected ChallengeInstanceData _challengeInstance;

		public ISkinnableItem Item { get; protected set; }

		public BreadcrumbNotificationNode ButtonNotificationNode => null;

		protected string SelectedSkin { get; private set; }

		protected override MultiButtonState[] GetButtonStates()
		{
			return null;
		}

		public void Initialize(ISkinnableItem item)
		{
		}

		public void SetSelectedSkin(string skinId)
		{
		}

		protected override void UpdateButton(string state)
		{
		}

		public void SetBundleOfferButton(SYBOButton bundleOfferButton)
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		protected void ShowPurchaseButton()
		{
		}

		protected void SetSelectedItemPrice(PriceDisplay priceDisplay)
		{
		}

		protected sealed override void OnButtonClicked(string state)
		{
		}

		protected sealed override void OnToggleClicked(string state, bool isOn)
		{
		}

		public virtual void OnUpgradeButtonToggled(bool isOn)
		{
		}

		protected virtual void OnCooldownButtonPressed()
		{
		}

		protected virtual void OnPlayButtonPressed()
		{
		}

		protected virtual void OnTryButtonPressed()
		{
		}

		protected virtual void OnTokensButtonPressed()
		{
		}

		protected virtual void OnViewSeasonHuntButtonPressed()
		{
		}

		protected virtual void OnViewChallengeButtonPressed()
		{
		}

		protected virtual IItemSkinIdentifier GetItemIdentifier()
		{
			return null;
		}

		protected virtual void OnSelectButtonPressed()
		{
		}

		protected virtual void OnPurchaseButtonPressed()
		{
		}

		protected bool IsShowingDefaultSkin()
		{
			return false;
		}
	}
}
