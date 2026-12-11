using System.Collections.Generic;

namespace Kiloo.Plugins.Facebook
{
	public class FacebookError
	{
		public enum Category
		{
			INVALID = 0,
			AUTHENTICATION_RETRY = 1,
			AUTHENTICATION_REOPEN_SESSION = 2,
			PERMISSION = 3,
			SERVER = 4,
			THROTTLING = 5,
			CANCELED = 6,
			OTHER = 7,
			BAD_REQUEST = 8,
			CLIENT = 9
		}

		public const int INVALID_ERROR_CODE = -1;

		public const int INVALID_HTTP_STATUS_CODE = -1;

		public Category category;

		public int requestStatusCode;

		public int errorCode;

		public int subErrorCode;

		public string errorType;

		public string errorMessage;

		public bool shouldNotifyUser;

		public string userActionMessage;

		public string exceptionType;

		public string exceptionMessage;

		public FacebookError()
		{
		}

		public FacebookError(IDictionary<string, object> error)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
