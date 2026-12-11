using System.Runtime.CompilerServices;

namespace System.Diagnostics.Tracing;

public class EventSource : IDisposable
{
	[ThreadStatic]
	private static byte m_EventSourceExceptionRecurenceCount;

	private static readonly byte[] namespaceBytes;

	private static readonly Guid AspNetEventSourceGuid;

	public bool IsEnabled()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return null;
	}

	protected EventSource()
	{
	}

	public void Dispose()
	{
	}

	~EventSource()
	{
	}
}
