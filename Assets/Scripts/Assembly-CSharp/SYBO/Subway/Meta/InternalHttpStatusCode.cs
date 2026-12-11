namespace SYBO.Subway.Meta
{
	public static class InternalHttpStatusCode
	{
		public const long OK = 200L;

		public const long CREATED = 201L;

		public const long ACCEPTED = 202L;

		public const long BAD_REQUEST = 400L;

		public const long UNAUTHORIZED = 401L;

		public const long UNSUPPORTED_VERSION = 403L;

		public const long NOT_FOUND = 404L;

		public const long CONFLICT = 409L;

		public const long TOO_MANY_REQUESTS = 429L;

		public const long INTERNAL_SERVER_ERROR = 500L;

		public const long SERVER_UNAVAILABLE = 503L;

		public static bool IsSuccess(long statusCode)
		{
			return false;
		}
	}
}
