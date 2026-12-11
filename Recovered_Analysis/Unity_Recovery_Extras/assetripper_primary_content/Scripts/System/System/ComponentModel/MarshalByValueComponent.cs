namespace System.ComponentModel;

[TypeConverter]
[DesignerCategory]
public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
{
	private static readonly object EventDisposed;

	private ISite site;

	private EventHandlerList events;

	public virtual ISite Site => null;

	~MarshalByValueComponent()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual object GetService(Type service)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
