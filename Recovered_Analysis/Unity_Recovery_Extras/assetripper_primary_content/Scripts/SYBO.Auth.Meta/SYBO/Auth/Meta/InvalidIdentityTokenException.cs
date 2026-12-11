namespace SYBO.Auth.Meta;

public class InvalidIdentityTokenException : InvalidTokenException
{
	public InvalidIdentityTokenException(string message)
		: base(null)
	{
	}
}
