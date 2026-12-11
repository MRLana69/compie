namespace System.Security.Cryptography.X509Certificates;

internal static class X509Helper2
{
	private class MyNativeHelper
	{
		public System.Security.Cryptography.X509Certificates.X509CertificateImpl Import(byte[] data, string password, X509KeyStorageFlags flags)
		{
			return null;
		}

		public System.Security.Cryptography.X509Certificates.X509CertificateImpl Import(X509Certificate cert)
		{
			return null;
		}
	}

	internal static void Initialize()
	{
	}

	internal static void ThrowIfContextInvalid(System.Security.Cryptography.X509Certificates.X509CertificateImpl impl)
	{
	}

	internal static X509Certificate2Impl Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags, bool disableProvider = false)
	{
		return null;
	}

	internal static X509Certificate2Impl Import(X509Certificate cert, bool disableProvider = false)
	{
		return null;
	}

	internal static X509ChainImpl CreateChainImpl(bool useMachineContext)
	{
		return null;
	}

	public static bool IsValid(X509ChainImpl impl)
	{
		return false;
	}

	internal static void ThrowIfContextInvalid(X509ChainImpl impl)
	{
	}

	internal static Exception GetInvalidChainContextException()
	{
		return null;
	}
}
