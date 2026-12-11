using System.Security.Cryptography.X509Certificates;
using Mono.Security.Interface;

namespace Mono.Net.Security;

internal static class SystemCertificateValidator
{
	private static bool is_macosx;

	private static X509KeyUsageFlags s_flags;

	static SystemCertificateValidator()
	{
	}

	public static X509Chain CreateX509Chain(X509CertificateCollection certs)
	{
		return null;
	}

	internal static bool NeedsChain(MonoTlsSettings settings)
	{
		return false;
	}
}
