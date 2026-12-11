using System;
using System.Threading;
using SYBO.Ads.Services;

namespace SYBO.Ads.NativeBridge;

public abstract class NativeServiceRequest<TResponse> : BaseServiceRequest<TResponse> where TResponse : NativeServiceResponse
{
	public NativeServiceRequest(Action<TResponse> response, CancellationTokenSource tokenSource)
		: base((Action<TResponse>)null, (CancellationTokenSource)null)
	{
	}

	public NativeServiceRequest(Action<TResponse> response, CancellationTokenSource tokenSource, int retries, int timeout)
		: base((Action<TResponse>)null, (CancellationTokenSource)null)
	{
	}

	public abstract void Execute(string bridgeObjectName);
}
