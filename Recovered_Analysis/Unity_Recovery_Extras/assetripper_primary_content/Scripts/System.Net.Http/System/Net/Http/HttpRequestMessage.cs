using System.Net.Http.Headers;

namespace System.Net.Http;

public class HttpRequestMessage : IDisposable
{
	private HttpRequestHeaders headers;

	private HttpMethod method;

	private Version version;

	private Uri uri;

	private bool is_used;

	private bool disposed;

	public HttpContent Content { get; set; }

	public HttpRequestHeaders Headers => null;

	public HttpMethod Method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Uri RequestUri
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Version Version => null;

	public HttpRequestMessage(HttpMethod method, string requestUri)
	{
	}

	public HttpRequestMessage(HttpMethod method, Uri requestUri)
	{
	}

	private static bool IsAllowedAbsoluteUri(Uri uri)
	{
		return false;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	internal bool SetIsUsed()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
