using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class PauseSlice : Slice
	{
		private const string LeavingContentKey = "ui.shortTexts.runProgressLost";

		[SerializeField]
		private MissionStatusOverview _missionStatusOverview;

		private bool _resumedOrQuit;

		public override void PrepareShow()
		{
		}

		private void HandleFeedbackStarted()
		{
		}

		private void HandleFeedbackDone()
		{
		}

		public void HandleOnResumeButtonClicked()
		{
		}

		public void HandleOnQuitButtonClicked()
		{
		}

		private void HandleOnQuitDialogResult(UIDialogWindowResult dialogWindowResult)
		{
		}

		public override void PrepareHide()
		{
		}

		public override void UpdateContext()
		{
		}
	}
}
