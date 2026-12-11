namespace SYBO.Auth.Meta;

public class ProviderAlreadyLinkedException : ProviderException
{
	public ProviderAlreadyLinkedException(AuthProvider provider, string message)
		: base(default, null)
	{
	}
}
