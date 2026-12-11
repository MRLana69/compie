using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.App
{
	public class MockRequestResolver : RequestResolver
	{
		private string _id;

		private Dictionary<HttpMethod, Dictionary<string, Func<RestResponse>>> _resolvers;

		public MockRequestResolver(string id, Log logger, HttpClient httpClient)
			: base(null, null)
		{
		}

		protected void RegisterResolver(HttpMethod method, string url, Func<RestResponse> resolver)
		{
		}

		protected Func<RestResponse> Get(HttpMethod method, string url)
		{
			return null;
		}

		public override Task<T> SendRequest<T>(string url, HttpMethod method, HttpContent content = null, bool addAuthToken = true, Func<string, T> transform = null)
		{
			return null;
		}
	}
}
