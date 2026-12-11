namespace SYBO.Auth.Meta;

public class InvalidUserException : AuthException
{
	public InvalidUserException(string message)
		: base(null)
	{
	}
}
