using System;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoardCrewActionButtonWidget : BoardActionButtonWidget
	{
		[SerializeField]
		private UITimeUpdater _cooldownTimerUpdater;

		[SerializeField]
		private PriceDisplay _cooldownPriceDisplay;

		[SerializeField]
		private GameObject _cooldownElement;

		[SerializeField]
		private PurchaseButton _alternativeCooldownSkipButton;

		[SerializeField]
		private TMP_Text _cooldownText;

		[SerializeField]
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

		protected override void OnTryButtonPressed()
		{
		}

		private void OnSkipCooldownResult(PurchaseEventData purchaseEventData)
		{
		}

		protected override void OnPlayButtonPressed()
		{
		}

		private void ShowCooldownButton()
		{
		}

		private void HandleAlternativeSkipButtonPressed(PurchaseButton.PurchaseButtonResult result)
		{
		}

		private void SkipCooldown(bool useAlternativeCost)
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
