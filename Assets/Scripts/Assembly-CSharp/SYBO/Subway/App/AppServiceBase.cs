using System;
using System.Net.Http;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.App
{
	public class AppServiceBase
	{
		private HttpClient _httpClient;

		private string _endpoint;

		private Log _logger;

		private RequestResolver _resolver;

		private string _id;

		protected virtual string ServiceVersion => null;

		protected AppServiceBase(string id)
		{
		}

		public void Setup(string endpoint)
		{
		}

		public void Setup(Log logger, HttpClient httpClient)
		{
		}

		protected Task<TResponse> CallAsync<TData, TResponse>(string url, TData data, Func<string, TData, Task<TResponse>> request) where TResponse : RestResponse
		{
			return null;
		}

		protected Task<TResponse> CallAsync<TData, TResponse>(string url, string version, TData data, Func<string, TData, Task<TResponse>> request) where TResponse : RestResponse
		{
			return null;
		}

		protected Task<T> Get<T>(string relativeUrl, string queryString = null) where T : RestResponse, new()
		{
			return null;
		}

		protected Task<T> GetNoAuth<T>(string relativeUrl, string queryString = null, Func<string, T> transform = null) where T : RestResponse, new()
		{
			return null;
		}

		protected Task<T> Post<T>(string relativeUrl, object data = null) where T : RestResponse, new()
		{
			return null;
		}

		private Task<T> SendRequest<T>(string url, HttpMethod method, HttpContent content = null, bool addAuthToken = true, Func<string, T> transform = null) where T : RestResponse, new()
		{
			return null;
		}

		private string PrintHeaders()
		{
			return null;
		}
	}
}
