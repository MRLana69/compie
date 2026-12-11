using System;
using System.IO;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Interface;

namespace Mono.Unity;

internal class UnityTlsProvider : MonoTlsProvider
{
	public override string Name => null;

	public override Guid ID => default;

	public override bool SupportsSslStream => false;

	public override bool SupportsMonoExtensions => false;

	public override bool SupportsConnectionInfo => false;

	internal override bool SupportsCleanShutdown => false;

	public override SslProtocols SupportedProtocols => SslProtocols.None;

	public override IMonoSslStream CreateSslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsSettings settings = null)
	{
		return null;
	}

	internal override IMonoSslStream CreateSslStreamInternal(SslStream sslStream, Stream innerStream, bool leaveInnerStreamOpen, MonoTlsSettings settings)
	{
		return null;
	}

	internal override bool ValidateCertificate(Mono.Security.Interface.ICertificateValidator2 validator, string targetHost, bool serverMode, X509CertificateCollection certificates, bool wantsChain, ref X509Chain chain, ref MonoSslPolicyErrors errors, ref int status11)
	{
		return false;
	}
}
