using System.Net;

namespace SYBO.Subway.App
{
	public class AppServiceSettings
	{
		public AppServiceMockStrategy Mock;

		public bool EnforceStatusCode;

		public int DelayInMS;

		public HttpStatusCode DefaultStatusCode;
	}
}
