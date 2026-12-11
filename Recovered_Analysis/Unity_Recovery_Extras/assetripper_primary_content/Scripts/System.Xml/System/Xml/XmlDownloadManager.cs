using System.Collections;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Threading.Tasks;

namespace System.Xml;

internal class XmlDownloadManager
{
	private Hashtable connections;

	internal Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
	{
		return null;
	}

	private Stream GetNonFileStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
	{
		return null;
	}

	internal void Remove(string host)
	{
	}

	internal Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
	{
		return null;
	}

	private Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
	{
		return null;
	}
}
