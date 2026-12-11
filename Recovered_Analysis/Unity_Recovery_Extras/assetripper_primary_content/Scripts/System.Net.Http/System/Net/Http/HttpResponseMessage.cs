using System.Net.Http.Headers;

namespace System.Net.Http;

public class HttpResponseMessage : IDisposable
{
	private HttpResponseHeaders headers;

	private string reasonPhrase;

	private HttpStatusCode statusCode;

	private Version version;

	private bool disposed;

	public HttpContent Content { get; set; }

	public HttpResponseHeaders Headers => null;

	public bool IsSuccessStatusCode => false;

	public string ReasonPhrase
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HttpRequestMessage RequestMessage { set; }

	public HttpStatusCode StatusCode
	{
		get
		{
			return (HttpStatusCode)0;
		}
		set
		{
		}
	}

	public Version Version => null;

	public HttpResponseMessage()
	{
	}

	public HttpResponseMessage(HttpStatusCode statusCode)
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
