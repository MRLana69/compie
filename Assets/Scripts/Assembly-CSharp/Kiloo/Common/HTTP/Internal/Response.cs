namespace Kiloo.Common.HTTP.Internal
{
	internal class Response : IResponse
	{
		public int status { get; internal set; }

		public string message { get; internal set; }

		public byte[] bytes { get; internal set; }

		public Headers headers { get; internal set; }

		public ResponseCategory category => ResponseCategory.Unknown;

		public Response(int status, string message, Headers headers, byte[] bytes)
		{
		}

		public Response(Headers headers, byte[] bytes)
		{
		}
	}
}
