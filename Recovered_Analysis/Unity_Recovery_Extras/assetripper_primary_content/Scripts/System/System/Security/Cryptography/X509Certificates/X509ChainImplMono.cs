namespace System.Security.Cryptography.X509Certificates;

internal class X509ChainImplMono : X509ChainImpl
{
	private StoreLocation location;

	private X509ChainElementCollection elements;

	private X509ChainPolicy policy;

	private X509ChainStatus[] status;

	private static X509ChainStatus[] Empty;

	private AsymmetricAlgorithm working_public_key;

	private X509ChainElement bce_restriction;

	private X509Certificate2Collection roots;

	private X509Certificate2Collection cas;

	private X509Store root_store;

	private X509Store ca_store;

	private X509Store user_root_store;

	private X509Store user_ca_store;

	private X509Certificate2Collection collection;

	public override bool IsValid => false;

	public override X509ChainElementCollection ChainElements => null;

	public override X509ChainPolicy ChainPolicy
	{
		set
		{
		}
	}

	public X509ChainImplMono(bool useMachineContext)
	{
	}

	public override void Reset()
	{
	}
}
