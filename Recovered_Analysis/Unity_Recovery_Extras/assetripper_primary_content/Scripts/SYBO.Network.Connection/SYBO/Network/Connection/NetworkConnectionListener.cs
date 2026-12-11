using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.HTTP;
using SYBO.Singletons;
using UnityEngine.Scripting;

namespace SYBO.Network.Connection;

[Preserve]
public class NetworkConnectionListener : Singleton<NetworkConnectionListener>
{
	private Log _logger;

	private NCListenerSettings _ncListenerSettings;

	private NCListenerPlugin _plugin;

	private TaskScheduler _mainThreadScheduler;

	private CancellationTokenSource _cancellationTokenSource;

	private bool _appInPause;

	private int _expBackOff;

	private int _maxExpBackOff;

	private DateTime _nextInternetCheckTime;

	private bool _internetCheckDone;

	private readonly object _syncLock;

	private NetworkStatus _networkStatus;

	private ServerTimeHelper _serverTimeHelper;

	[CompilerGenerated]
	private Action<NetworkStatus> NetworkStatusChanged;

	private bool _isInternetAvailable;

	private int _lastInternetCheckTimeMS;

	[CompilerGenerated]
	private Action<bool> m_InternetAvailabilityChanged;

	private IHttpRequester _httpRequester;

	private readonly Stopwatch _stopwatch;

	public DateTime ServerTime => default;

	public bool HasFetchedServerTime => false;

	public NetworkStatus CurrentNetworkStatus
	{
		get
		{
			return NetworkStatus.NoConnection;
		}
		private set
		{
		}
	}

	public bool IsInitialized => false;

	public bool IsInternetAvailable
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public event Action<bool> InternetAvailabilityChanged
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

	public void Initialize(IHttpRequester requester, Log logger)
	{
	}

	public Task<bool> ScheduleInternetConnectionCheck(CancellationToken ct)
	{
		return null;
	}

	private void CreateAppStateListener()
	{
	}

	private Task PollNetworkReachability()
	{
		return null;
	}

	private Task<DateTime> PerformInternetCheck(CancellationToken ct)
	{
		return null;
	}

	private Task<bool> PerformNativeInternetCheck(CancellationToken token)
	{
		return null;
	}

	private CancellationTokenSource GetCancellationTokenSource(CancellationToken cancellationToken)
	{
		return null;
	}

	private void SetNextInternetCheckDate(DateTime time)
	{
	}

	private bool ShouldCheckInternet()
	{
		return false;
	}

	private void NotifyInternetAvailabilityChanged(bool status)
	{
	}

	private void NotifyNetworkConnectionStatusChanged(NetworkStatus status)
	{
	}

	public override void Initialize()
	{
	}

	public override void InitializeForEditor()
	{
	}
}
