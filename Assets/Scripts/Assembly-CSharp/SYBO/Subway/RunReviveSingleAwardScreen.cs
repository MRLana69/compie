using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Analytics;
using UnityEngine;

namespace SYBO.Subway
{
	public class RunReviveSingleAwardScreen : RunReviveScreen
	{
		[SerializeField]
		private GameObject _bonusRoot;

		[SerializeField]
		private ImageLoader _bonusIconLoader;

		[SerializeField]
		private TextMeshProLocalized _bonusName;

		private ActiveSingleReviveBonus Bonus => null;

		protected override void NotifyAnalytics(ReviveChoiceInfo info)
		{
		}

		protected override ReviveChoiceType GetBonusAdType()
		{
			return ReviveChoiceType.None;
		}

		public override void PrepareShow()
		{
		}

		protected override void OnAdWatchedSuccess()
		{
		}

		protected override bool ShouldRaiseAdEvents()
		{
			return false;
		}

		protected override void SetupBonusInformation()
		{
		}

		protected override void OnUserClickOutside()
		{
		}

		protected override void OnBonusAnimationPlay()
		{
		}
	}
}
