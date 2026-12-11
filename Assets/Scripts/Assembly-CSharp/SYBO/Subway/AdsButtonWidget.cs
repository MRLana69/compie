using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using SYBO.Ads.Data;
using SYBO.Ads.RewardedAd;
using SYBO.Ads.Services;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class AdsButtonWidget : SYBOButton, IRewardedAdListener
	{
		private const string ConnectionErrorKey = "ui.dropdown.connectionError";

		private const string CheckSettingsKey = "ui.dropdown.checkSettings";

		private const float DelayDismissInteractionBlockerTime = 1f;

		[SerializeField]
		private Transform _visualsRoot;

		[SerializeField]
		private GameObject _enabledState;

		[SerializeField]
		private GameObject _disabledState;

		[SerializeField]
		private GameObject _failureState;

		[SerializeField]
		private AdsButtonAnalyticsType _analyticsType;

		[CompilerGenerated]
		private Action m_OnWatchedAdSuccess;

		[CompilerGenerated]
		private Action m_OnWatchedAdFailure;

		[CompilerGenerated]
		private Action m_OnAdStarted;

		[CompilerGenerated]
		private Action m_OnAdAvailable;

		[CompilerGenerated]
		private Action m_OnAdRequestFailure;

		[CompilerGenerated]
		private Action m_OnAdRequestedManually;

		[CompilerGenerated]
		private Action<AdVisualState> m_OnStateChanged;

		private bool _hasTrackExistence;

		private AbstractRewardedAd _rewardedAd;

		private IContinuationAd _continuationAd;

		private string _screenName;

		private AdPlacementData _adPlacement;

		private RequestType _requestType;

		private CancellationTokenSource _tokenSource;

		private Coroutine _interactionBlockerCoroutineHandler;

		private bool _hasRequestedToWatch;

		private AdResponse _lastAdResponse;

		private bool _isReady;

		private bool _hasBeenDestroyed;

		public event Action OnWatchedAdSuccess
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnWatchedAdFailure
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAdStarted
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAdAvailable
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAdRequestFailure
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAdRequestedManually
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<AdVisualState> OnStateChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Hide()
		{
		}

		protected override void OnAwake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void InitializeContinuationAd()
		{
		}

		public void Initialize(AdPlacementData data, RequestType requestType = RequestType.Single)
		{
		}

		private void Request()
		{
		}

		private void RequestOrPlay()
		{
		}

		public bool IsReadyToPlay()
		{
			return false;
		}

		private void OnAdResponse(AdResponse resp)
		{
		}

		private void Dismiss()
		{
		}

		private void NetworkStatusChanged(bool newStatus)
		{
		}

		private void SetState(AdVisualState state)
		{
		}

		private void HideAllVisuals()
		{
		}

		public void OnRewardedAdClosed(RewardedAdStatus status, Placement placement)
		{
		}

		private void ResetInteraction()
		{
		}

		public void OnRewardedAdWatchFailure()
		{
		}

		private void NotifySuccess()
		{
		}

		private void OnContinuationEnded()
		{
		}

		private void NotifyFailure()
		{
		}

		protected override void Clicked()
		{
		}

		private void PlayAd()
		{
		}

		private void StartDelayedBlockerActivation()
		{
		}

		private void StopDelayedBlockerDeactivation()
		{
		}

		private IEnumerator DelayDismissInteractionBlocker()
		{
			return null;
		}

		private void ShowUserConnectionProblemWarning()
		{
		}

		private void TrackAdClicked()
		{
		}

		private void TrackAdServed(bool hasCompleted)
		{
		}

		private void OnDestroy()
		{
		}

		public void FakeClick()
		{
		}
	}
}
