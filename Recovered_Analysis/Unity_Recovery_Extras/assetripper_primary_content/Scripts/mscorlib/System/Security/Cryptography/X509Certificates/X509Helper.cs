using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

internal static class X509Helper
{
	private static INativeCertificateHelper nativeHelper;

	internal static void InstallNativeHelper(INativeCertificateHelper helper)
	{
	}

	public static X509CertificateImpl InitFromHandle(IntPtr handle)
	{
		return null;
	}

	private static X509CertificateImpl Import(byte[] rawData)
	{
		return null;
	}

	public static X509CertificateImpl InitFromCertificate(X509Certificate cert)
	{
		return null;
	}

	public static X509CertificateImpl InitFromCertificate(X509CertificateImpl impl)
	{
		return null;
	}

	public static bool IsValid(X509CertificateImpl impl)
	{
		return false;
	}

	internal static void ThrowIfContextInvalid(X509CertificateImpl impl)
	{
	}

	internal static Exception GetInvalidContextException()
	{
		return null;
	}

	internal static Mono.Security.X509.X509Certificate ImportPkcs12(byte[] rawData, string password)
	{
		return null;
	}

	private static byte[] PEM(string type, byte[] data)
	{
		return null;
	}

	private static byte[] ConvertData(byte[] data)
	{
		return null;
	}

	private static X509CertificateImpl ImportCore(byte[] rawData)
	{
		return null;
	}

	public static X509CertificateImpl Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
	{
		return null;
	}

	public static byte[] Export(X509CertificateImpl impl, X509ContentType contentType, byte[] password)
	{
		return null;
	}

	public static bool Equals(X509CertificateImpl first, X509CertificateImpl second)
	{
		return false;
	}

	public static string ToHexString(byte[] data)
	{
		return null;
	}
}
