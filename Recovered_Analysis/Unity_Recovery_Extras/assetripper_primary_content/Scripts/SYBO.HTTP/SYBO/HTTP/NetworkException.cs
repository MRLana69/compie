using System;

namespace SYBO.HTTP;

public class NetworkException : Exception
{
	public NetworkException(string message)
	{
	}

	public NetworkException(string message, Exception inner)
	{
	}
}
