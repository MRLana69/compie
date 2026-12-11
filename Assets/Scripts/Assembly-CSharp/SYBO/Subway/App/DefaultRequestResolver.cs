using System;
using System.Net.Http;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.App
{
	public class DefaultRequestResolver : RequestResolver
	{
		public DefaultRequestResolver(Log logger, HttpClient httpClient)
			: base(null, null)
		{
		}

		public override Task<T> SendRequest<T>(string url, HttpMethod method, HttpContent content = null, bool addAuthToken = true, Func<string, T> transform = null)
		{
			return null;
		}
	}
}
