using System;
using SYBO.Ads.Services;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class RewardedAdWatchingControl : MonoBehaviour
	{
		[SerializeField]
		private RequestType _adRequestType;

		[SerializeField]
		protected AdsButtonWidget _watchAdButton;

		[SerializeField]
		private RewardItemWidget _rewardVisuals;

		[SerializeField]
		private GameObject _visualsRoot;

		public Action<RewardItemData> OnAdWatchedSuccess;

		public Action OnAdWatchedFailed;

		public Action OnAdRequestFailed;

		protected RewardItemData Reward;

		protected AdPlacementData AdPlacementData;

		public bool VisualsActive => false;

		public abstract AdPlacementOptionsId GetAdPlacementOptionsId();

		private void OnEnable()
		{
		}

		private void OnProfileLoaded(ProfileModel obj)
		{
		}

		protected virtual void OnInnerEnabled()
		{
		}

		private void OnDisable()
		{
		}

		protected virtual void OnInnerDisable()
		{
		}

		protected virtual void OnAdButtonStateChanged(AdVisualState state)
		{
		}

		private void OnNetworkChanged(bool status)
		{
		}

		public virtual void Initialize(AdPlacementData data)
		{
		}

		protected virtual RewardItemData GetNextVideoReward()
		{
			return null;
		}

		protected virtual void UpdateVisuals()
		{
		}

		protected virtual void WatchAdButton_OnAdStarted()
		{
		}

		protected void WatchAdButton_OnWatchedAdFailure()
		{
		}

		protected void WatchAdButton_OnAdRequestFailure()
		{
		}

		protected virtual void WatchAdButton_OnWatchedAdSuccess()
		{
		}

		private void WatchAdButton_OnAdAvailable()
		{
		}

		public void SetVisualsActive(bool active)
		{
		}

		protected void SetRewardVisualsActive(bool active)
		{
		}

		private void SetButtonActive(bool active)
		{
		}

		public void Dismiss()
		{
		}
	}
}
