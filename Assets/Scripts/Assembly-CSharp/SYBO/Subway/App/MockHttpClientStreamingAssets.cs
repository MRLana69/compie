using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Subway.App
{
	public class MockHttpClientStreamingAssets : HttpClient
	{
		private string _serviceName;

		public MockHttpClientStreamingAssets(string serviceName)
		{
		}

		public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
