namespace SYBO.Auth.Meta;

public class ProviderNotLinkedException : ProviderException
{
	public ProviderNotLinkedException(AuthProvider provider, string message)
		: base(default, null)
	{
	}
}
