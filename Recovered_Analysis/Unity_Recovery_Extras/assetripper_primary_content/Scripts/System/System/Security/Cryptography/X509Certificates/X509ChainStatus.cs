namespace System.Security.Cryptography.X509Certificates;

public struct X509ChainStatus
{
	private X509ChainStatusFlags status = X509ChainStatusFlags.NoError;

	private string info = null;

	internal X509ChainStatus(X509ChainStatusFlags flag)
	{
	}

	internal static string GetInformation(X509ChainStatusFlags flags)
	{
		return null;
	}
}
