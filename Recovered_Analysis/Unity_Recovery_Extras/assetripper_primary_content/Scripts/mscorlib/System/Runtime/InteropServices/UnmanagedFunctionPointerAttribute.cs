namespace System.Runtime.InteropServices;

public sealed class UnmanagedFunctionPointerAttribute : Attribute
{
	private CallingConvention m_callingConvention;

	public CharSet CharSet;

	public bool BestFitMapping;

	public bool ThrowOnUnmappableChar;

	public bool SetLastError;

	public UnmanagedFunctionPointerAttribute(CallingConvention callingConvention)
	{
	}
}
