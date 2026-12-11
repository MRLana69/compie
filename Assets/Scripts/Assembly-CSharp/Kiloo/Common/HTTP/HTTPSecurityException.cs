using System;

namespace Kiloo.Common.HTTP
{
	public class HTTPSecurityException : HTTPException
	{
		public HTTPSecurityException(string message)
			: base(null)
		{
		}

		public HTTPSecurityException(string message, Exception innerException)
			: base(null)
		{
		}
	}
}
