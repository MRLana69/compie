namespace SYBO.Auth.Meta;

public class ProviderCredentialsException : ProviderException
{
	public ProviderCredentialsException(AuthProvider provider, string message)
		: base(default, null)
	{
	}
}
