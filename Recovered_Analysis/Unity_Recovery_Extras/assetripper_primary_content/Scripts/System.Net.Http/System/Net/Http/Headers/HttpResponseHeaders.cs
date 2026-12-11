namespace System.Net.Http.Headers;

public sealed class HttpResponseHeaders : HttpHeaders
{
	public DateTimeOffset? Date => null;

	internal HttpResponseHeaders()
	{
	}
}
