namespace System.Net.Http.Headers;

public sealed class HttpContentHeaders : HttpHeaders
{
	private readonly HttpContent content;

	public long? ContentLength => null;

	public MediaTypeHeaderValue ContentType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal HttpContentHeaders(HttpContent content)
	{
	}
}
