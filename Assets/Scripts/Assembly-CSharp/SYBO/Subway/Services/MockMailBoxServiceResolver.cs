using System.Net.Http;
using SYBO.Core.Logging;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class MockMailBoxServiceResolver : MockRequestResolver
	{
		public MockMailBoxServiceResolver(string id, HttpClient httpClient, Log logger)
			: base(null, null, null)
		{
		}
	}
}
