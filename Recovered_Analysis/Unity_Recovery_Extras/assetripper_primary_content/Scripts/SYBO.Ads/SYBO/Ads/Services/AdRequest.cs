using System;
using System.Threading;

namespace SYBO.Ads.Services;

public abstract class AdRequest : BaseServiceRequest<AdResponse>
{
	protected readonly RequestType _requestType;

	public string Placement { get; }

	public AdRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, RequestType type = RequestType.Multiple)
		: base((Action<AdResponse>)null, (CancellationTokenSource)null)
	{
	}

	public AdRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, int retries, int timeout, RequestType type = RequestType.Multiple)
		: base((Action<AdResponse>)null, (CancellationTokenSource)null)
	{
	}
}
