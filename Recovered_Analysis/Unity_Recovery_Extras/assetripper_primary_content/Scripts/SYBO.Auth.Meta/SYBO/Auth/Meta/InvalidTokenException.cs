namespace SYBO.Auth.Meta;

public class InvalidTokenException : AuthException
{
	public InvalidTokenException(string message)
		: base(null)
	{
	}
}
