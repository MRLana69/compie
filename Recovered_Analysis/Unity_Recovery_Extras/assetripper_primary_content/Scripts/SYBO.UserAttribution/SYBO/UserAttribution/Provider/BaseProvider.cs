using System.Collections.Generic;
using SYBO.Core.Logging;
using SYBO.UserAttribution.Configuration;
using SYBO.UserAttribution.Utility;

namespace SYBO.UserAttribution.Provider;

public abstract class BaseProvider : IInstanceValidator
{
	protected ProviderConfiguration _configuration;

	protected UserData _currentUser;

	protected Log Logger { get; }

	public bool IsInitialized { get; protected set; }

	public BaseProvider(Log logger)
	{
	}

	public abstract bool IsValidInstance();

	protected virtual void InitializeInternal()
	{
	}

	public void Initialize(ProviderConfiguration config, UserData user)
	{
	}

	public bool HasGDPRConsent()
	{
		return false;
	}

	public virtual void SetGDPRConsent(bool consent)
	{
	}

	public abstract void TrackEvent(string eventName, Dictionary<string, string> eventData = null);

	public virtual void TrackIAP(decimal price, string currency)
	{
	}

	public virtual void TrackCustomRevenue(string eventName, string currency, double amount, string productSKU = null, string productName = null, string productCategory = null, int productQuantity = 0, double productPrice = 0.0)
	{
	}

	public virtual void TrackAdRevenue(string mediationName, string currencyCode, float revenue, Dictionary<string, object> impressionData)
	{
	}

	public abstract void SetServerUninstallToken(byte[] token);

	protected void PrintEvent(string eventName, Dictionary<string, string> eventData)
	{
	}
}
