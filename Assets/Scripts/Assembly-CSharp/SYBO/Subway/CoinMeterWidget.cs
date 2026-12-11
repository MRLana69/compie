using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Models.Challenge;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CoinMeterWidget : BaseChallengeWidget
	{
		[SerializeField]
		private int _animationSpeed;

		[SerializeField]
		private CoinMeterProgressBar _progressBar_A;

		[SerializeField]
		private CoinMeterProgressBar _progressBar_B;

		private CoinMeterProgressBar _currentShownProgressBar;

		private CoinMeterProgressBar _currentHiddenProgressBar;

		[SerializeField]
		private Color _normalColor;

		[SerializeField]
		private Color _normalHighlightColor;

		[SerializeField]
		private Color _fullColor;

		[SerializeField]
		private Color _fullHighlightColor;

		[SerializeField]
		private NumberLocalized _coinsText;

		[SerializeField]
		private TMP_Text _currentGroupText;

		[SerializeField]
		private GameObject _upArrow;

		[SerializeField]
		private GameObject _downArrow;

		[SerializeField]
		private CoinMeterRewardWidget _rewardWidget;

		[SerializeField]
		private CoinMeterRewardWidget _finalRewardWidget;

		[SerializeField]
		private RectTransform _coinTooltipAnchor;

		private bool _isAnimating;

		private int _changeWhileAnimating;

		public override void DisplayChallenge(ChallengeInstanceData challengeInstance, Camera renderCamera, Transform renderModelsRoot, bool accessEnabled = true)
		{
		}

		private void RefreshUI()
		{
		}

		private void RefreshTierControl()
		{
		}

		public void MoveTiers(int change)
		{
		}

		private void HandleEnterComplete()
		{
		}

		private void SetProgressBarColor(Color color, Color highlightColor)
		{
		}

		public void ShowCoinTooltip()
		{
		}

		public void HandleClaimRewardClicked(int index)
		{
		}

		private CoinMeterRewardWidget GetPrefabForIndex(int index, int tierLength)
		{
			return null;
		}

		private void OnDisable()
		{
		}
	}
}
