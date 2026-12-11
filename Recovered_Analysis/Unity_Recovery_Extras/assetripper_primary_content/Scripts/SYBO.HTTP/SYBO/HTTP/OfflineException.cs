using System;

namespace SYBO.HTTP;

public class OfflineException : NetworkException
{
	public OfflineException(string message)
		: base(null)
	{
	}

	public OfflineException(string message, Exception inner)
		: base(null)
	{
	}
}
