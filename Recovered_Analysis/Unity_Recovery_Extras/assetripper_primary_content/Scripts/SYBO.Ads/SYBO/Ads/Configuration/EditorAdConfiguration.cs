using System;
using UnityEngine;

namespace SYBO.Ads.Configuration;

[Serializable]
public class EditorAdConfiguration : AdConfiguration
{
	public enum AdAvailability
	{
		Always = 0,
		Never = 1,
		Sometimes = 2
	}

	public enum WatchFailureType
	{
		ForceClose = 0,
		ManualClose = 1
	}

	[Serializable]
	public class RewardedAdRequestConfiguration
	{
		private const int DefaultRewardedAdRequestTimeout = 20;

		private const int DefaultWatchDuration = 5;

		private const float DefaultRequestTimeoutProbability = 0.5f;

		private const float DefaultAdWatchFailureRate = 0f;

		private const int DefaultRequestWaitTime = 3;

		private const int DefaultAvailabilityChangeDelay = 0;

		private const float DefaultAdOpenDelay = 0f;

		[SerializeField]
		private int _requestTimeout;

		[SerializeField]
		private AdAvailability _adAvailability;

		[SerializeField]
		private int _watchDuration;

		[SerializeField]
		private float _requestTimeoutProbability;

		[SerializeField]
		private float _watchFailureRate;

		[SerializeField]
		private int _requestWaitTime;

		[SerializeField]
		private int _availabilityChangeDelay;

		[SerializeField]
		private WatchFailureType _watchFailureType;

		[SerializeField]
		private string _cappedAdPlacement;

		[SerializeField]
		private float _adOpenDelay;

		[SerializeField]
		private int _adClosedDelay;

		public int RequestTimeout => 0;

		public AdAvailability AdAvailability => AdAvailability.Always;

		public int WatchDuration => 0;

		public float RequestTimeoutProbability => 0f;

		public int RequestWaitTime => 0;

		public float WatchFailureRate => 0f;

		public int AvailabilityChangeDelay => 0;

		public WatchFailureType WatchFailureType => WatchFailureType.ForceClose;

		public string CappedAdPlacement => null;

		public float AdOpenDelay => 0f;

		public int AdClosedDelay => 0;

		public bool IsAdPlacementCapped(string placement)
		{
			return false;
		}
	}

	[Serializable]
	public class InterstitialRequestConfiguration
	{
		private const int DefaultWatchDuration = 5;

		private const int DefaultRequestTimeout = 5;

		private const float DefaultAdWatchFailureRate = 0f;

		private const float DefaultRequestFailureRate = 0f;

		private const float DefaultRequestRestartDelay = 5f;

		private const int DefaultRequestWaitTime = 3;

		[SerializeField]
		private int _requestTimeout;

		[SerializeField]
		private int _watchDuration;

		[SerializeField]
		private float _requestFailureRate;

		[SerializeField]
		private float _watchFailureRate;

		[SerializeField]
		private int _requestWaitTime;

		[SerializeField]
		private float _requestRestartDelay;

		[SerializeField]
		private string _cappedAdPlacement;

		[SerializeField]
		private float _adClosedDelay;

		public int RequestTimeout => 0;

		public int WatchDuration => 0;

		public int RequestWaitTime => 0;

		public float WatchFailureRate => 0f;

		public float RequestFailureRate => 0f;

		public float RequestRestartDelay => 0f;

		public string CappedAdPlacement => null;

		public float AdClosedDelay => 0f;

		public bool IsAdPlacementCapped(string placement)
		{
			return false;
		}
	}

	public const string AllAdPlacementsCappedOption = "All";

	public const string NoneAdPlacementsCappedOption = "None";

	[SerializeField]
	private RewardedAdRequestConfiguration _rewardedAdRequestConfig;

	[SerializeField]
	private InterstitialRequestConfiguration _interstitialRequestConfig;

	[SerializeField]
	private int _editorAdCanvasSortOrder;

	public RewardedAdRequestConfiguration RewardedAdRequestConfig => null;

	public InterstitialRequestConfiguration InterstitialRequestConfig => null;

	public int EditorAdCanvasSortOrder => 0;
}
