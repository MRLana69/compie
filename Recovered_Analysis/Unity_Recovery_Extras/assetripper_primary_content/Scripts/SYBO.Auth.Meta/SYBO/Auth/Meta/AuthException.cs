using System;

namespace SYBO.Auth.Meta;

public class AuthException : Exception
{
	public AuthException(string message)
	{
	}

	public AuthException(string message, Exception inner)
	{
	}
}
