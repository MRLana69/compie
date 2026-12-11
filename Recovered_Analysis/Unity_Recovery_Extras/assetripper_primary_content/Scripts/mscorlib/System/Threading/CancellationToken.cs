using System.Runtime.CompilerServices;

namespace System.Threading;

public struct CancellationToken
{
	private CancellationTokenSource m_source = null;

	private static readonly Action<object> s_ActionToActionObjShunt;

	public static CancellationToken None => default;

	public bool IsCancellationRequested => false;

	public bool CanBeCanceled => false;

	internal CancellationToken(CancellationTokenSource source)
	{
	}

	private static void ActionToActionObjShunt(object obj)
	{
	}

	public CancellationTokenRegistration Register(Action callback)
	{
		return default;
	}

	public CancellationTokenRegistration Register(Action<object> callback, object state)
	{
		return default;
	}

	internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<object> callback, object state)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext, bool useExecutionContext)
	{
		return default;
	}

	public bool Equals(CancellationToken other)
	{
		return false;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(CancellationToken left, CancellationToken right)
	{
		return false;
	}

	public static bool operator !=(CancellationToken left, CancellationToken right)
	{
		return false;
	}

	public void ThrowIfCancellationRequested()
	{
	}

	internal void ThrowIfSourceDisposed()
	{
	}

	private void ThrowOperationCanceledException()
	{
	}

	private static void ThrowObjectDisposedException()
	{
	}
}
