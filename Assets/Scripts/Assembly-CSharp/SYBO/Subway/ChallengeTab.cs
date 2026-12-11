using System;
using System.Collections.Generic;
using System.Threading;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Challenge;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeTab : TabbedPanel
	{
		private const string NotEnoughMultiplier = "ui.challengeCity.challengeLocked";

		private const string MultiplierPack = "multiplier_pack";

		private const string WelcomePack = "chili_welcomepack_03";

		[SerializeField]
		private bool _alwaysShow;

		[SerializeField]
		private ChallengeHeaderWidget _challengeHeaderWidget;

		[SerializeField]
		protected GameObject _noCurrentChallengeUI;

		[SerializeField]
		private GameObject _notEnoughModifierUI;

		[SerializeField]
		private TextMeshProLocalized _notEnoughModifierText;

		[SerializeField]
		private TextMeshProUGUI _notEnoughModifierIconText;

		[SerializeField]
		private SYBOButton _multiplierBundleButton;

		[SerializeField]
		private GameObject _challengeUI;

		[SerializeField]
		private ChallengeWidget _challengeWidget;

		[SerializeField]
		private CoinMeterWidget _coinMeterWidget;

		[SerializeField]
		private EliteChallengeOverWidget _eliteChallengeOverUI;

		[SerializeField]
		private GameObject _claimAllRewardsUI;

		[SerializeField]
		private SYBOButton _claimAllButton;

		[SerializeField]
		private ProfileImageLoaderWidget _mainUserProfileWidget;

		[SerializeField]
		private RectTransform _flyingCurrencyOutset;

		protected string _challengeId;

		protected ChallengeInstanceData _challengeInstance;

		private ChallengeGroup _challengeGroup;

		private CancellationTokenSource _cancellationTokenSource;

		private readonly TimeSpan _requestRetryMinTime;

		private DateTime _lastRequestTime;

		private bool _hasCreatedTabContent;

		private bool _accessEnabled;

		public ToggleButton TabButton;

		private Camera _renderCamera;

		private Transform _renderModelsRoot;

		private void Awake()
		{
		}

		public virtual void Initialize(ChallengeInstanceData challengeInstance, ToggleButton challengeButton, Camera renderCamera, Transform renderModelsRoot, bool accessEnabled = true)
		{
		}

		protected void UpdateNotifications()
		{
		}

		private void GetChallengeGroup()
		{
		}

		protected override void OnEnable()
		{
		}

		private void OnPurchaseComplete(ProductData product)
		{
		}

		private void OpenMultiplierBundle()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnGameDataProcessed()
		{
		}

		private void RemoveAllListeners()
		{
		}

		private bool HasAvailableChallenge()
		{
			return false;
		}

		private void HandleChallengeGroupUpdated(ChallengeGroup challengeGroup)
		{
		}

		protected virtual void UpdateVisuals()
		{
		}

		private void PickAndShowBottomUI()
		{
		}

		private void UpdateRelatedChallenge()
		{
		}

		private void DisplayChallenge(ChallengeInstanceData challengeInstance, BaseChallengeWidget widget)
		{
		}

		private void HideBottomUI()
		{
		}

		private void HandleClaimAllPressed()
		{
		}

		private void OnRewardsClaimed()
		{
		}

		private void RefreshChallengeInstance(ChallengeInstanceData challengeInstance)
		{
		}

		private void TryToFetchGroup()
		{
		}

		private void ShowCurrencyForRewards(List<RewardItemData> rewards)
		{
		}

		public void MarkAsSeen(bool seen)
		{
		}

		private string GetLocalizedNotEnoughMultiplierText()
		{
			return null;
		}
	}
}
