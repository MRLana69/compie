using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Subway.App
{
	public class MockHttpClientEditor : HttpClient
	{
		private string _serviceName;

		public MockHttpClientEditor(string serviceName)
		{
		}

		public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
