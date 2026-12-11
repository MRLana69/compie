using System;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterCrewActionButtonWidget : CharacterActionButtonWidget
	{
		[SerializeField]
		private UITimeUpdater _cooldownTimerUpdater;

		[SerializeField]
		private PriceDisplay _cooldownPriceDisplay;

		[SerializeField]
		private GameObject _totalCooldownElement;

		[SerializeField]
		private GameObject _cooldownElement;

		[SerializeField]
		private TMP_Text _cooldownText;

		[SerializeField]
		private PurchaseButton _skipCooldownButton;

		[SerializeField]
		private PurchaseButton _skipCooldownWithAdsButton;

		[SerializeField]
		[Space]
		private ImageLoader _playChallengeIconLoader;

		[SerializeField]
		private ImageLoader _tryChallengeIconLoader;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private const string CooldownTextKey = "ui.challenge.cooldown";

		public Action HandleTravel { get; set; }

		public ChallengeRequirements ChallengeRequirements { get; set; }

		public string ChallengeID { get; set; }

		public ChallengeUIData ChallengeUIData { get; set; }

		protected override void Awake()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override string GetButtonType()
		{
			return null;
		}

		protected override void UpdateButton(string state)
		{
		}

		protected override void OnCooldownButtonPressed()
		{
		}

		private void OnSkipCooldownResultWithCurrency(PurchaseEventData purchaseEventData)
		{
		}

		private void OnSkipCooldownResult(PurchaseEventData purchaseEventData)
		{
		}

		protected override void OnTryButtonPressed()
		{
		}

		protected override void OnPlayButtonPressed()
		{
		}

		private void ShowCooldownButton()
		{
		}

		private void SetUpSkipCooldownButton(PurchaseButton button, Currency skipCost)
		{
		}

		private void HandleAlternativeSkipButtonPressed(PurchaseButton.PurchaseButtonResult result)
		{
		}

		private void SkipCooldown(bool useAlternativeCost, bool isWithCurrency = true)
		{
		}

		private void ShowPlayButton()
		{
		}

		private void ShowTryButton()
		{
		}

		private void UpdateCooldownTime()
		{
		}
	}
}
