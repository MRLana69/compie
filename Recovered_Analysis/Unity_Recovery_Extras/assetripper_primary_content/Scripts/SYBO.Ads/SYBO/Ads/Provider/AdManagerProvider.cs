using System;
using SYBO.Ads.Configuration;
using SYBO.Ads.Data;
using SYBO.Core.Logging;

namespace SYBO.Ads.Provider;

public abstract class AdManagerProvider<T> : BaseAdManagerProvider where T : AdConfiguration
{
	protected T _configuration;

	public AdManagerProvider(Log logger)
		: base(null)
	{
	}

	public override void Initialize(AdConfiguration configuration, AdUserData user, bool disableAutoAdLoading)
	{
	}

	public override void SetupSegmentReceivedListener(Action<string> listener)
	{
	}

	public override void ForceUserDataSet(string dataSetName)
	{
	}

	protected abstract void InitializeInternal(AdUserData user, bool disableAutoAdLoading);
}
