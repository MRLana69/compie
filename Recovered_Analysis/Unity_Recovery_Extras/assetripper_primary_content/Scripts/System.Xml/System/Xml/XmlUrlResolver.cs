using System.Net;
using System.Net.Cache;
using System.Threading.Tasks;

namespace System.Xml;

public class XmlUrlResolver : XmlResolver
{
	private static object s_DownloadManager;

	private ICredentials _credentials;

	private IWebProxy _proxy;

	private RequestCachePolicy _cachePolicy;

	private static XmlDownloadManager DownloadManager => null;

	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
	{
		return null;
	}

	public override Uri ResolveUri(Uri baseUri, string relativeUri)
	{
		return null;
	}

	public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
	{
		return null;
	}
}
