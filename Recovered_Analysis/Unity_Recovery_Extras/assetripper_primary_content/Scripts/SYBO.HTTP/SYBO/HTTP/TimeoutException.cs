using System;

namespace SYBO.HTTP;

public class TimeoutException : NetworkException
{
	public TimeoutException(string message, Exception inner)
		: base(null)
	{
	}
}
