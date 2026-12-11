using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Analytics;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class RunReviveMultipleAwardsScreen : RunReviveScreen
	{
		[SerializeField]
		private MultipleReviveRewardItem[] _reviveItems;

		[SerializeField]
		private GameObject _rewardsContainer;

		[SerializeField]
		private GameObject _continueObj;

		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private GameObject _keyCounterObj;

		[SerializeField]
		private GameObject _noBonusPurchaseButton;

		[SerializeField]
		private TextMeshProUGUI _noBonusUseKeysButtonText;

		[SerializeField]
		private TextMeshProLocalized _adsButtonText;

		private int _currentIndex;

		private int _totalLength;

		private ActiveMultipleReviveBonus Bonus => null;

		protected override void NotifyAnalytics(ReviveChoiceInfo info)
		{
		}

		protected override void OnBonusAnimationPlay()
		{
		}

		protected override ReviveChoiceType GetBonusAdType()
		{
			return ReviveChoiceType.None;
		}

		protected override void SetupBonusInformation()
		{
		}

		protected override void SetNoKeyRevive()
		{
		}

		protected override void SetNoActiveAds()
		{
		}

		protected override void SetNoActiveBonus()
		{
		}

		private string GetWatchText()
		{
			return null;
		}

		private string GetBonusText()
		{
			return null;
		}

		private void OnCloseClick()
		{
		}

		protected override void OnAdWatchedSuccess()
		{
		}

		protected override bool ShouldRaiseAdEvents()
		{
			return false;
		}

		protected override void OnUserClickOutside()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
