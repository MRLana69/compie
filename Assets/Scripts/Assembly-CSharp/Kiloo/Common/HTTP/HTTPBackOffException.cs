using System;

namespace Kiloo.Common.HTTP
{
	public class HTTPBackOffException : HTTPException
	{
		public HTTPBackOffException(string message)
			: base(null)
		{
		}

		public HTTPBackOffException(string message, Exception innerException)
			: base(null)
		{
		}
	}
}
