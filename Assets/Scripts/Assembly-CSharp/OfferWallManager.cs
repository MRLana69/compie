using System;
using System.Runtime.CompilerServices;

public class OfferWallManager
{
	private enum RequestStates
	{
		NotStarted = 0,
		InProgress = 1,
		Succeeded = 2,
		Failed = 3
	}

	private const string OFFERWALL_DISABLED_ONLINE_SETTING = "offerwall_disabled";

	private const bool DEFAULT_DISABLED_ONLINE_SETTING = false;

	private const int DEFAULT_REWARDS_REFRESH_INTERVAL_AFTER_FAIL = 30;

	private const int DEFAULT_REWARDS_REFRESH_INTERVAL_AFTER_SUCCESS = 120;

	private static OfferWallManager _instance;

	private static bool _isOfferwallActive;

	private RequestStates _requestCreditsState;

	private DateTime _lastTimeRewardsWereRequested;

	private string _lastOriginForShow;

	private bool _listenersSet;

	private int MINIMUM_SUPPORTED_ANDROID_API;

	private string CURRENT_OFFERWALL_PROVIDER;

	[CompilerGenerated]
	private Action m_onOfferWallReceived;

	[CompilerGenerated]
	private Action<int> m_onPendingRewardsReceived;

	public static bool isOfferwallActive
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public static OfferWallManager instance => null;

	private bool isOfferWallDisabled => false;

	public event Action onOfferWallReceived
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

	public event Action<int> onPendingRewardsReceived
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

	private string GetSDKAppID()
	{
		return null;
	}

	private bool HasTimeIntervalPassedSinceDate(DateTime lastRequestDateTime, int timeInterval)
	{
		return false;
	}

	public void Initialize()
	{
	}

	private void OnRestrictionChanged()
	{
	}

	private void SetListeners()
	{
	}

	public bool IsOfferWallAllowed()
	{
		return false;
	}

	public void ShowOfferWall(string origin)
	{
	}

	public bool IsOfferWallAvailable()
	{
		return false;
	}

	public void GetPendingRewards()
	{
	}

	private void PayoutRewardToUser(int rewardAmount)
	{
	}

	private void OnOfferWallAvailable(string message)
	{
	}

	private void OnViewDidAppear()
	{
	}

	private void OnViewShowFailed(string error)
	{
	}

	private void OnOfferWallAdCredited(string message)
	{
	}

	private void OnViewDidDisappear()
	{
	}

	private void OnGetOfferWallCreditsFailed(string error)
	{
	}

	private void Log(string message)
	{
	}

	private void LogError(string message)
	{
	}
}
