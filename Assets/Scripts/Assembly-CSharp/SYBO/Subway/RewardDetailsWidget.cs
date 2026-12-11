using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.State;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class RewardDetailsWidget : MonoBehaviour
	{
		private const int MinimumMultiplier = 2;

		private const string BoardUnlockedKey = "ui.boards.youUnlocked";

		private const string EventCoinsAmountKey = "ui.eventCoins.amountEventCoins";

		private const string SeasonHuntTokensRewardText = "products.seasonHuntTokens.rewardText";

		private const string SeasonHuntTokensRewardSubtitle = "products.seasonHuntTokens.rewardSubtitle";

		[SerializeField]
		private GameObject _detailsInfoRoot;

		[SerializeField]
		private GameObject _multiplierInfoRoot;

		[SerializeField]
		private GameObject _sharedGroupRoot;

		[SerializeField]
		private TextMeshProUGUI _rewardHeaderText;

		[SerializeField]
		private TextMeshProUGUI _rewardText;

		[SerializeField]
		private TextMeshProUGUI _rewardSubtitleText;

		[SerializeField]
		private PriceDisplay _tokenProgressDisplay;

		[SerializeField]
		private GameObject _eventCoinsRoot;

		[SerializeField]
		private TextMeshProUGUI _ecCityText;

		[SerializeField]
		private TextMeshProUGUI _ecAmountText;

		[SerializeField]
		private GameObject _seasonHuntTitle;

		[SerializeField]
		private SeasonHuntTokenImageLoader _seasonHuntImage;

		[SerializeField]
		private TextMeshProUGUI _multipliedRewardHeaderText;

		[SerializeField]
		private TextMeshProUGUI _multipliedRewardDescriptionText;

		[SerializeField]
		private TextMeshProUGUI _multipliedRewardSubtitleText;

		[SerializeField]
		private RewardMultiplierAdWatchingControl _adWatchingControl;

		private int _currentMultiplier;

		private LegacyEventLibrary _eventLibrary;

		public RewardItemData DisplayedReward { get; private set; }

		private void OnEnable()
		{
		}

		public void SetData(RewardItemData reward, bool isSeasonHuntReward, int? multiplier = null)
		{
		}

		public void Cleanup()
		{
		}

		private void ShowRewardDetails(RewardItemData reward)
		{
		}

		private void ShowScoreMultiplier(RewardItemData reward)
		{
		}

		private void ShowSeasonHuntTokenDetails(RewardItemData reward)
		{
		}

		private void ShowCityDetails(RewardItemData reward)
		{
		}

		private void ShowCurrencyDetails(RewardItemData reward)
		{
		}

		private void ShowTrophyDetails(RewardItemData reward)
		{
		}

		private void ShowHoverboardDetails(RewardItemData reward)
		{
		}

		private void ShowTokenInfo(TMP_Text descriptionText, TMP_Text subtitleText, CurrencyType currencyType, int value)
		{
		}

		private void ShowMultiplierRewardInfo(RewardItemData reward)
		{
		}

		private void ShowMultiplierCurrencyInfo(RewardItemData reward, CurrencyType currencyType)
		{
		}

		private void ShowMultiplierTrophyInfo(RewardItemData reward)
		{
		}

		private void HandleRewardedAdSuccess(RewardItemData reward)
		{
		}

		private void HandleRewardedAdFailure()
		{
		}
	}
}
