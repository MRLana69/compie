using JetBrains.Annotations;
using Kiloo.Common.Ads;
using UI.FreeStuff;
using UnityEngine;

namespace UI.Popups
{
	public class SaveMeVideoPopup : UIPopup
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private RewardForVideoButton _videoButton;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void BackButtonPressed()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		private void UpdateButtonStates()
		{
		}

		private void PlayAdVideo()
		{
		}

		private void OnVideoOverlayClosed()
		{
		}

		private void OnShowVideoFailure(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationsInfo)
		{
		}

		private void OnDismissedVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		[UsedImplicitly]
		public void OnCloseClicked()
		{
		}
	}
}
