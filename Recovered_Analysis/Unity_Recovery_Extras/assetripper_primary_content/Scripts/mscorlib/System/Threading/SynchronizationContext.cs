using System.Runtime.CompilerServices;

namespace System.Threading;

public class SynchronizationContext
{
	private SynchronizationContextProperties _props;

	private static Type s_cachedPreparedType1;

	private static Type s_cachedPreparedType2;

	private static Type s_cachedPreparedType3;

	private static Type s_cachedPreparedType4;

	private static Type s_cachedPreparedType5;

	public static SynchronizationContext Current => null;

	internal static SynchronizationContext CurrentNoFlow
	{
		[FriendAccessAllowed]
		get
		{
			return null;
		}
	}

	public virtual void Send(SendOrPostCallback d, object state)
	{
	}

	public virtual void Post(SendOrPostCallback d, object state)
	{
	}

	public virtual void OperationStarted()
	{
	}

	public virtual void OperationCompleted()
	{
	}

	public static void SetSynchronizationContext(SynchronizationContext syncContext)
	{
	}

	private static SynchronizationContext GetThreadLocalContext()
	{
		return null;
	}

	public virtual SynchronizationContext CreateCopy()
	{
		return null;
	}
}
