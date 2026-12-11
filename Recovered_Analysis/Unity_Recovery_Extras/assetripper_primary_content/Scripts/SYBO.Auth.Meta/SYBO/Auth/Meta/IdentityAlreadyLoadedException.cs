namespace SYBO.Auth.Meta;

public class IdentityAlreadyLoadedException : AuthException
{
	public IdentityAlreadyLoadedException(string message)
		: base(null)
	{
	}
}
