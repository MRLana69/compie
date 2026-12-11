namespace System.Security.Cryptography.X509Certificates;

internal abstract class X509ChainImpl : IDisposable
{
	public abstract bool IsValid { get; }

	public abstract X509ChainElementCollection ChainElements { get; }

	public abstract X509ChainPolicy ChainPolicy { set; }

	protected void ThrowIfContextInvalid()
	{
	}

	public abstract void Reset();

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	~X509ChainImpl()
	{
	}
}
