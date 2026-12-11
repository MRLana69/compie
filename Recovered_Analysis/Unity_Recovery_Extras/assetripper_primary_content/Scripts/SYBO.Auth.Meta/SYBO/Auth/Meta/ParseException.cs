using System;

namespace SYBO.Auth.Meta;

public class ParseException : AuthException
{
	public ParseException(Exception inner)
		: base(null)
	{
	}
}
