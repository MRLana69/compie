using System.Runtime.ConstrainedExecution;

namespace System.Runtime.InteropServices;

[StructLayout((LayoutKind)0)]
public abstract class SafeHandle : CriticalFinalizerObject, IDisposable
{
	protected IntPtr handle;

	private int _state;

	private bool _ownsHandle;

	private bool _fullyInitialized;

	private const int RefCount_Mask = 2147483644;

	private const int RefCount_One = 4;

	public bool IsClosed => false;

	public abstract bool IsInvalid { get; }

	protected SafeHandle(IntPtr invalidHandleValue, bool ownsHandle)
	{
	}

	~SafeHandle()
	{
	}

	protected void SetHandle(IntPtr handle)
	{
	}

	public IntPtr DangerousGetHandle()
	{
		return (IntPtr)0;
	}

	public void Close()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	protected abstract bool ReleaseHandle();

	public void SetHandleAsInvalid()
	{
	}

	public void DangerousAddRef(ref bool success)
	{
	}

	public void DangerousRelease()
	{
	}

	private void InternalDispose()
	{
	}

	private void InternalFinalize()
	{
	}

	private void DangerousReleaseInternal(bool dispose)
	{
	}
}
