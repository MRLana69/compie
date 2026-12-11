namespace SYBO.Auth.Meta;

public class InvalidResponseException : AuthException
{
	public InvalidResponseException(string message)
		: base(null)
	{
	}
}
