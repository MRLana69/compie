namespace SYBO.Auth.Meta;

public class ProviderException : AuthException
{
	public readonly AuthProvider Provider;

	public ProviderException(AuthProvider provider, string message)
		: base(null)
	{
	}
}
