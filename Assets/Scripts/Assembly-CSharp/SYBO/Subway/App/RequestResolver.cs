using System;
using System.Net.Http;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.App
{
	public abstract class RequestResolver
	{
		protected Log _logger;

		protected HttpClient _httpClient;

		protected RequestResolver(Log logger, HttpClient httpClient)
		{
		}

		public abstract Task<T> SendRequest<T>(string url, HttpMethod method, HttpContent content = null, bool addAuthToken = true, Func<string, T> transform = null) where T : RestResponse, new();
	}
}
