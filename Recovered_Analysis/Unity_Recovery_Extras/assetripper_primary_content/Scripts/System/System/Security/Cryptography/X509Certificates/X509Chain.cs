namespace System.Security.Cryptography.X509Certificates;

public class X509Chain : IDisposable
{
	private X509ChainImpl impl;

	internal X509ChainImpl Impl => null;

	public X509ChainElementCollection ChainElements => null;

	public X509ChainPolicy ChainPolicy
	{
		set
		{
		}
	}

	public X509Chain()
	{
	}

	public X509Chain(bool useMachineContext)
	{
	}

	internal X509Chain(X509ChainImpl impl)
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	~X509Chain()
	{
	}
}
