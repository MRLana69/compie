namespace SYBO.Auth.Meta;

public class ProviderConflictException : ProviderException
{
	public ProviderConflictException(AuthProvider provider, string message)
		: base(default, null)
	{
	}
}
