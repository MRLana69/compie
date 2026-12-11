using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Interface;

namespace Mono.Net.Security;

internal class ChainValidationHelper : ICertificateValidator
{
	private readonly object sender;

	private readonly MonoTlsSettings settings;

	private readonly MonoTlsProvider provider;

	private readonly ServerCertValidationCallback certValidationCallback;

	private readonly LocalCertSelectionCallback certSelectionCallback;

	private readonly ServerCertValidationCallbackWrapper callbackWrapper;

	private readonly MonoTlsStream tlsStream;

	private readonly HttpWebRequest request;

	public MonoTlsSettings Settings => null;

	internal static ICertificateValidator GetInternalValidator(MonoTlsProvider provider, MonoTlsSettings settings)
	{
		return null;
	}

	internal static ChainValidationHelper Create(MonoTlsProvider provider, ref MonoTlsSettings settings, MonoTlsStream stream)
	{
		return null;
	}

	private ChainValidationHelper(MonoTlsProvider provider, MonoTlsSettings settings, bool cloneSettings, MonoTlsStream stream, ServerCertValidationCallbackWrapper callbackWrapper)
	{
	}

	private static X509Certificate DefaultSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers)
	{
		return null;
	}

	public bool SelectClientCertificate(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers, out X509Certificate clientCertificate)
	{
		clientCertificate = null;
		return false;
	}

	public ValidationResult ValidateCertificate(string host, bool serverMode, X509Certificate leaf, X509Chain chain)
	{
		return null;
	}

	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors)
	{
		return null;
	}

	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, ref X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors)
	{
		return null;
	}
}
