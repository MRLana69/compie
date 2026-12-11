using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

internal class WebConnectionTunnel
{
	private enum NtlmAuthState
	{
		None = 0,
		Challenge = 1,
		Response = 2
	}

	private HttpWebRequest connectRequest;

	private NtlmAuthState ntlmAuthState;

	public HttpWebRequest Request { get; }

	public Uri ConnectUri { get; }

	public bool Success { get; private set; }

	public bool CloseConnection { get; private set; }

	public int StatusCode { get; private set; }

	private string StatusDescription { set; }

	public string[] Challenge { get; private set; }

	public WebHeaderCollection Headers { get; private set; }

	public Version ProxyVersion { get; private set; }

	public byte[] Data { get; private set; }

	public WebConnectionTunnel(HttpWebRequest request, Uri connectUri)
	{
	}

	internal Task Initialize(Stream stream, CancellationToken cancellationToken)
	{
		return null;
	}

	private Task<(WebHeaderCollection, byte[], int)> ReadHeaders(Stream stream, CancellationToken cancellationToken)
	{
		return null;
	}

	private void FlushContents(Stream stream, int contentLength)
	{
	}
}
