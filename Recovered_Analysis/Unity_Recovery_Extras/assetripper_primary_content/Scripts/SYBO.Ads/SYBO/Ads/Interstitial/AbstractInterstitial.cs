using System.Diagnostics;
using SYBO.Core.Logging;

namespace SYBO.Ads.Interstitial;

public abstract class AbstractInterstitial
{
	private IInterstitialListener _listener;

	protected readonly Log _logger;

	private readonly Stopwatch _watch;

	private readonly int _instanceID;

	private static int InstanceIDCounter;

	public InterstitialStatus Status { get; private set; }

	public string PlacementName { get; set; }

	public bool IsActive => false;

	public long LoadingTimeMS { get; private set; }

	public AbstractInterstitial(Log logger, string placementName, IInterstitialListener listener)
	{
	}

	public void RemoveListener()
	{
	}

	protected abstract void Dispose();

	internal void Play()
	{
	}

	protected abstract void PresentAd();

	protected void OnInterstitialShown()
	{
	}

	protected void OnInterstitialClosed()
	{
	}

	protected void OnInterstitialFailure()
	{
	}
}
