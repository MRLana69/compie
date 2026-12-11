namespace System.Runtime.InteropServices;

public struct HandleRef(object wrapper, IntPtr handle)
{
	internal object m_wrapper = null;

	internal IntPtr m_handle = (IntPtr)0;

	public IntPtr Handle => (IntPtr)0;

	public static explicit operator IntPtr(HandleRef value)
	{
		return (IntPtr)0;
	}
}
