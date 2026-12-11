using System.Threading;
using System.Threading.Tasks;

namespace Mono.Net.Security;

internal abstract class AsyncProtocolRequest
{
	private int Started;

	private int RequestedSize;

	private int WriteRequested;

	private readonly object locker;

	public MobileAuthenticatedStream Parent { get; }

	public bool RunSynchronously { get; }

	public string Name => null;

	public int UserResult { get; protected set; }

	public AsyncProtocolRequest(MobileAuthenticatedStream parent, bool sync)
	{
	}

	internal void RequestRead(int size)
	{
	}

	internal void RequestWrite()
	{
	}

	internal Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken)
	{
		return null;
	}

	private Task ProcessOperation(CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<int?> InnerRead(CancellationToken cancellationToken)
	{
		return null;
	}

	protected abstract AsyncOperationStatus Run(AsyncOperationStatus status);

	public override string ToString()
	{
		return null;
	}
}
