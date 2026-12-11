using System.Collections;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MainMenuSlice : BaseMainMenuSlice
	{
		[SerializeField]
		private TMP_Text _highscoreText;

		[SerializeField]
		private PromotionsButtonWidget _promotionsButtonWidget;

		[SerializeField]
		private HuntsMainMenuWidget _huntsWidget;

		[SerializeField]
		private MainMenuAdWatchingControl _rewardedAdWatchingControl;

		[SerializeField]
		private MainMenuInterstitialsControl _interstitialsControl;

		[SerializeField]
		private FTUEPopupNotification _ftueSocialNotification;

		private Coroutine _interstitialsNextFrameCheck;

		private PopupCollection _eligablePopups;

		private NavigationManager NavigationManager => null;

		public override void PrepareShow()
		{
		}

		private void RefreshUI()
		{
		}

		private void HandleNavigationManagerGoBack()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void ViewFullyShown()
		{
		}

		private void ProcessViewFullyShown()
		{
		}

		private IEnumerator OnNextFrameInterstitialCheck()
		{
			return null;
		}

		private bool TryToShowPendingRedeemCodes()
		{
			return false;
		}

		private void OnAnyAdClosed()
		{
		}

		public override void UpdateContext()
		{
		}

		private void OnStatsChanged(ModelBase model = null)
		{
		}

		private void OnProfileMerged(ProfileModel model)
		{
		}

		private void OnExternalPopupReceived()
		{
		}
	}
}
