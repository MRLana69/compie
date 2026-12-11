using System.Collections.Generic;
using System.Threading.Tasks;

namespace SYBO.Ads.Services;

public abstract class BaseService<T1, T2> where T1 : BaseServiceRequest<T2> where T2 : BaseServiceResponse, new()
{
	private readonly Queue<T1> _requestQueue;

	private readonly ConcurrentRingBuffer<T2> _responseQueue;

	private int _idCounter;

	private bool _skip;

	private TaskScheduler Scheduler { get; }

	public void EnqueueRequest(T1 request)
	{
	}

	protected void EnqueueResponse(T2 response)
	{
	}

	public virtual void Update()
	{
	}

	private void SendAsync(T1 request)
	{
	}

	protected virtual T2 GenerateNewResponse(ResponseStatus status, int id)
	{
		return null;
	}

	protected abstract void OnStartRequest(T1 request);

	protected abstract bool IsRequestCompleted(T1 request);
}
