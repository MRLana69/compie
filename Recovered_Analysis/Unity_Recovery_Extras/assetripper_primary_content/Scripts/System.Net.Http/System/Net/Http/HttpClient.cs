using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

public class HttpClient : HttpMessageInvoker
{
	private static readonly TimeSpan TimeoutDefault;

	private Uri base_address;

	private CancellationTokenSource cts;

	private bool disposed;

	private HttpRequestHeaders headers;

	private long buffer_size;

	private TimeSpan timeout;

	public HttpRequestHeaders DefaultRequestHeaders => null;

	public long MaxResponseContentBufferSize => 0L;

	public TimeSpan Timeout
	{
		set
		{
		}
	}

	public HttpClient()
		: base(null, disposeHandler: false)
	{
	}

	public HttpClient(HttpMessageHandler handler)
		: base(null, disposeHandler: false)
	{
	}

	public HttpClient(HttpMessageHandler handler, bool disposeHandler)
		: base(null, disposeHandler: false)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<HttpResponseMessage> SendAsyncWorker(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
	{
		return null;
	}
}
