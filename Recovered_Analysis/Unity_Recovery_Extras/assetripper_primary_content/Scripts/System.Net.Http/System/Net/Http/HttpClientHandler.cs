using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

public class HttpClientHandler : HttpMessageHandler
{
	private static long groupCounter;

	private bool allowAutoRedirect;

	private DecompressionMethods automaticDecompression;

	private CookieContainer cookieContainer;

	private ICredentials credentials;

	private int maxAutomaticRedirections;

	private long maxRequestContentBufferSize;

	private bool preAuthenticate;

	private IWebProxy proxy;

	private bool useCookies;

	private bool useDefaultCredentials;

	private bool useProxy;

	private bool sentRequest;

	private string connectionGroupName;

	private bool disposed;

	internal TimeSpan? Timeout;

	public CookieContainer CookieContainer => null;

	public long MaxRequestContentBufferSize => 0L;

	public IWebProxy Proxy
	{
		set
		{
		}
	}

	public bool UseProxy
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal void EnsureModifiability()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	internal virtual HttpWebRequest CreateWebRequest(HttpRequestMessage request)
	{
		return null;
	}

	private HttpResponseMessage CreateResponseMessage(HttpWebResponse wr, HttpRequestMessage requestMessage, CancellationToken cancellationToken)
	{
		return null;
	}

	private static bool MethodHasBody(HttpMethod method)
	{
		return false;
	}

	protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}
}
