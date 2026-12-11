using System;

namespace SYBO.Tower;

public class NotfoundException : UnavailableException
{
	public NotfoundException(string message)
		: base(null)
	{
	}

	public NotfoundException(string message, Exception inner)
		: base(null)
	{
	}
}
