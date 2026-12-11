namespace Mono.Security.Interface;

public static class CertificateValidationHelper
{
	private static readonly bool noX509Chain;

	private static readonly bool supportsTrustAnchors;

	static CertificateValidationHelper()
	{
	}

	internal static ICertificateValidator2 GetInternalValidator(MonoTlsSettings settings, MonoTlsProvider provider)
	{
		return null;
	}
}
