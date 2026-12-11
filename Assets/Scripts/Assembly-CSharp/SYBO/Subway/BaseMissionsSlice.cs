using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class BaseMissionsSlice : InfoSlice
	{
		[SerializeField]
		private MissionStatusOverview _missionsOverviewWidget;

		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private GameObject _continueTextRoot;

		public override void PrepareShow()
		{
		}

		private void HandleFeedbackStarted()
		{
		}

		private void HandleFeedbackDone()
		{
		}

		public override void PrepareHide()
		{
		}

		private void HandleClose()
		{
		}
	}
}
