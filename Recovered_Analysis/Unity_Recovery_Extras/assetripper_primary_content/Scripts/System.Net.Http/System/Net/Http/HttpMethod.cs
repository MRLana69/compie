namespace System.Net.Http;

public class HttpMethod : IEquatable<HttpMethod>
{
	private static readonly HttpMethod delete_method;

	private static readonly HttpMethod get_method;

	private static readonly HttpMethod head_method;

	private static readonly HttpMethod options_method;

	private static readonly HttpMethod post_method;

	private static readonly HttpMethod put_method;

	private static readonly HttpMethod trace_method;

	private readonly string method;

	public static HttpMethod Get => null;

	public static HttpMethod Head => null;

	public string Method => null;

	public static HttpMethod Options => null;

	public static HttpMethod Post => null;

	public static HttpMethod Trace => null;

	public HttpMethod(string method)
	{
	}

	public static bool operator ==(HttpMethod left, HttpMethod right)
	{
		return false;
	}

	public bool Equals(HttpMethod other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
