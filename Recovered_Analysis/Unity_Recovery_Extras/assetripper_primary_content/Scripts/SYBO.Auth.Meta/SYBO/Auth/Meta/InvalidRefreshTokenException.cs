namespace SYBO.Auth.Meta;

public class InvalidRefreshTokenException : InvalidTokenException
{
	public InvalidRefreshTokenException(string message)
		: base(null)
	{
	}
}
