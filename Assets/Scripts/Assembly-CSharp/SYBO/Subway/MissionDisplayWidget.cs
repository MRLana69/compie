using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MissionDisplayWidget : MonoBehaviour
	{
		public Action OnMissionStateChanged;

		[SerializeField]
		private TextMeshProLocalized _description;

		[SerializeField]
		private ProgressBar _progressBar;

		[SerializeField]
		private TMP_Text _progressText;

		[SerializeField]
		private Color _missionTargetColor;

		[SerializeField]
		private GameObject _completeWithAdsRoot;

		[SerializeField]
		private AdsButtonWidget _watchAdsButton;

		[SerializeField]
		private SYBOButton _completeMissionButton;

		[SerializeField]
		private PriceDisplay _skipMissionPrice;

		[SerializeField]
		private GameObject _iconRoot;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private GameObject _inProgressGroupRoot;

		[SerializeField]
		private GameObject _completedGroupRoot;

		[SerializeField]
		private GameObject _checkmark;

		[SerializeField]
		private GameObject _completedText;

		[SerializeField]
		private MissionDisplayFeedbackConfig _feedbackConfig;

		private bool _isAdInitialized;

		private MissionEntry _activeMission;

		public ProgressBar ProgressBar => null;

		public TMP_Text ProgressText => null;

		public GameObject InProgressGroupRoot => null;

		public GameObject CompletedGroupRoot => null;

		public GameObject Checkmark => null;

		public GameObject CompletedText => null;

		public void InitDisplay(MissionEntry activeMission)
		{
		}

		private void InitProgressBar()
		{
		}

		private void InitCompletedGroups()
		{
		}

		private void InitButtons()
		{
		}

		private void InitAdButton()
		{
		}

		public UIEnqueueFeedback TryGetProgressEnqueueFeedback()
		{
			return null;
		}

		public UIEnqueueFeedback TryGetCompletedEnqueueFeedback()
		{
			return null;
		}

		public UIEnqueueFeedback TryGetSwapEnqueueFeedback(MissionEntry data, Action callback = null)
		{
			return null;
		}

		public void TerminateDisplay()
		{
		}

		private void HandleSkipWithAdsFailure()
		{
		}

		private void HandlePurchaseFlowComplete(bool success)
		{
		}

		private void HandleCompleteMissionWithCurrency()
		{
		}

		private void WatchAdMissionComplete()
		{
		}

		public void DismissAdRequests()
		{
		}
	}
}
