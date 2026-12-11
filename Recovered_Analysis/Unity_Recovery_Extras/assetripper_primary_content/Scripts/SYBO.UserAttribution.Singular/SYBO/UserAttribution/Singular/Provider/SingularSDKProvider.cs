using System.Collections.Concurrent;
using System.Collections.Generic;
using JetBrains.Annotations;
using SYBO.Core.Logging;
using SYBO.UserAttribution.Provider;
using UnityEngine.Scripting;

namespace SYBO.UserAttribution.Singular.Provider;

[Preserve]
public class SingularSDKProvider : BaseProvider
{
	private const string SingularSDKGOName = "SingularSDKObject";

	private const int SingularSessionTimeoutInSec = 43200;

	private SingularSDK _callbackHandler;

	private int _initThreadManagedId;

	private readonly ConcurrentQueue<TrackingData> _dataQueue;

	private bool _appQuit;

	public SingularSDKProvider(Log logger)
		: base(null)
	{
	}

	public override bool IsValidInstance()
	{
		return false;
	}

	protected override void InitializeInternal()
	{
	}

	public override void SetGDPRConsent(bool consent)
	{
	}

	public override void SetServerUninstallToken(byte[] token)
	{
	}

	public override void TrackEvent(string eventName, Dictionary<string, string> eventData = null)
	{
	}

	public override void TrackIAP(decimal price, string currency)
	{
	}

	public override void TrackCustomRevenue(string eventName, [NotNull] string currency, double amount, string productSKU = null, string productName = "", string productCategory = "", int productQuantity = 0, double productPrice = 0.0)
	{
	}

	public override void TrackAdRevenue(string mediationName, string currencyCode, float revenue, Dictionary<string, object> impressionData)
	{
	}

	private void SingularAfterInit()
	{
	}

	private void StartMainThreadTask()
	{
	}

	private void ConsumeTrackingData(TrackingData data)
	{
	}

	private void ConsumeAdRevenueData(AdRevenueData data)
	{
	}

	private bool HasNonNullValueForKey(Dictionary<string, object> dict, string key)
	{
		return false;
	}
}
