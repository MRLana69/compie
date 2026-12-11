using System.Net;
using System.Net.Http.Headers;

namespace SYBO.Subway.App
{
	public class RestResponse
	{
		public bool IsSuccess;

		public HttpStatusCode StatusCode;

		public HttpHeaders Headers;

		public string RawResponse;

		public long Duration;

		public string TryGetHeader(string header, string fallback = "")
		{
			return null;
		}
	}
}
