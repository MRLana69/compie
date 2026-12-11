using System;
using System.Collections.Generic;
using SYBO.Core.Logging;
using SYBO.Singletons;
using SYBO.UserAttribution.Configuration;
using SYBO.UserAttribution.Provider;
using UnityEngine.Scripting;

namespace SYBO.UserAttribution;

[Preserve]
public class UserAttributionManager : Singleton<UserAttributionManager>
{
	private ProviderConfiguration _activeConfiguration;

	private BaseProvider _provider;

	public Action<Dictionary<string, object>> OnReceivedConversionData;

	public Action<Dictionary<string, string>> OnReceivedAttributionData;

	public Dictionary<string, string> ApplicationLaunchAttributionData;

	public Log Logger { get; private set; }

	public bool IsInitialized => false;

	public override void Initialize()
	{
	}

	public override void InitializeForEditor()
	{
	}

	public void Initialize(Log logger, UserData user)
	{
	}

	public void SetGDPRConsent(bool consent)
	{
	}

	public void SetUninstallToken(byte[] token)
	{
	}

	public void TrackLogin()
	{
	}

	public void TrackCompleteRegistration()
	{
	}

	public void TrackTutorialStart()
	{
	}

	public void TrackTutorialEnd()
	{
	}

	public void TrackIAP(decimal price, string currency)
	{
	}

	public void TrackFirstTimePurchase()
	{
	}

	public void TrackEvent(string eventName, Dictionary<string, object> eventData)
	{
	}

	public void TrackEvent(string eventName, Dictionary<string, string> eventData = null)
	{
	}

	public void TrackAdRevenue(string mediationName, string currencyCode, float revenue, Dictionary<string, object> impressionData)
	{
	}

	private void SetupDeepLinking()
	{
	}

	private void SetupAutomatedAdRevenueTrackers()
	{
	}

	private Dictionary<string, string> ResolveAttributionData(string data)
	{
		return null;
	}

	private Dictionary<string, string> GetAttributionDataFromUrl(string url)
	{
		return null;
	}
}
