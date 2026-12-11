using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Unity;

internal class X509ChainImplUnityTls : X509ChainImpl
{
	private X509ChainElementCollection elements;

	private UnityTls.unitytls_x509list_ref nativeCertificateChain;

	private X509ChainPolicy policy;

	private List<X509ChainStatus> chainStatusList;

	public override bool IsValid => false;

	internal UnityTls.unitytls_x509list_ref NativeCertificateChain => default;

	public override X509ChainElementCollection ChainElements => null;

	public override X509ChainPolicy ChainPolicy
	{
		set
		{
		}
	}

	internal X509ChainImplUnityTls(UnityTls.unitytls_x509list_ref nativeCertificateChain)
	{
	}

	public void AddStatus(X509ChainStatusFlags errorCode)
	{
	}

	public override void Reset()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
