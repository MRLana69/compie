using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

internal class WebOperation
{
	private CancellationTokenSource cts;

	private TaskCompletionSource<WebRequestStream> requestTask;

	private TaskCompletionSource<WebRequestStream> requestWrittenTask;

	private TaskCompletionSource<WebResponseStream> responseTask;

	private TaskCompletionSource<bool> completeResponseReadTask;

	private TaskCompletionSource<(bool, WebOperation)> finishedTask;

	private WebRequestStream writeStream;

	private WebResponseStream responseStream;

	private ExceptionDispatchInfo disposedInfo;

	private ExceptionDispatchInfo closedInfo;

	private WebOperation priorityRequest;

	private bool finishedReading;

	private int requestSent;

	public HttpWebRequest Request { get; }

	public WebConnection Connection { get; private set; }

	public ServicePoint ServicePoint { get; private set; }

	public BufferOffsetSize WriteBuffer { get; }

	public bool IsNtlmChallenge { get; }

	public bool Aborted => false;

	public bool Closed => false;

	public WebRequestStream WriteStream => null;

	public WebOperation(HttpWebRequest request, BufferOffsetSize writeBuffer, bool isNtlmChallenge, CancellationToken cancellationToken)
	{
	}

	public void Abort()
	{
	}

	public void Close()
	{
	}

	private void SetCanceled()
	{
	}

	private void SetError(Exception error)
	{
	}

	private (ExceptionDispatchInfo, bool) SetDisposed(ref ExceptionDispatchInfo field)
	{
		return default;
	}

	internal void ThrowIfDisposed()
	{
	}

	internal void ThrowIfDisposed(CancellationToken cancellationToken)
	{
	}

	internal void ThrowIfClosedOrDisposed()
	{
	}

	internal void ThrowIfClosedOrDisposed(CancellationToken cancellationToken)
	{
	}

	private void ThrowDisposed(ref ExceptionDispatchInfo field)
	{
	}

	internal void RegisterRequest(ServicePoint servicePoint, WebConnection connection)
	{
	}

	public void SetPriorityRequest(WebOperation operation)
	{
	}

	public Task<WebRequestStream> GetRequestStream()
	{
		return null;
	}

	public Task<WebResponseStream> GetResponseStream()
	{
		return null;
	}

	internal Task<(bool, WebOperation)> WaitForCompletion(bool ignoreErrors)
	{
		return null;
	}

	internal void Run()
	{
	}

	private void FinishReading()
	{
	}

	internal void CompleteRequestWritten(WebRequestStream stream, Exception error = null)
	{
	}

	internal void CompleteResponseRead(bool ok, Exception error = null)
	{
	}
}
