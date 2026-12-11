using System;
using System.Diagnostics;
using System.Threading;

namespace SYBO.Ads.Services;

public class BaseServiceRequest<T> where T : BaseServiceResponse
{
	private const double MinTimeout = 0.5;

	private readonly CancellationTokenSource _tokenSource;

	private readonly Stopwatch _watch;

	public int Id;

	private Action<T> ResponseCallback { get; set; }

	private int Retries { get; set; }

	public double Timeout { get; }

	public RequestStatus Status { get; private set; }

	public BaseServiceRequest(Action<T> response, CancellationTokenSource tokenSource)
	{
	}

	public BaseServiceRequest(Action<T> response, CancellationTokenSource tokenSource, int retries, int timeout)
	{
	}

	public bool CheckCancel()
	{
		return false;
	}

	public void CancelRequest()
	{
	}

	public void AddResponseCallback(Action<T> callback)
	{
	}

	internal void OnSent()
	{
	}

	internal void OnResponse(T response)
	{
	}

	public double ElapsedSeconds()
	{
		return 0.0;
	}

	public bool CanRetry()
	{
		return false;
	}

	public void Retry()
	{
	}
}
