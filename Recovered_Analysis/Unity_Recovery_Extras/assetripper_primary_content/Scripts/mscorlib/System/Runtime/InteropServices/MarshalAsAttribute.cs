namespace System.Runtime.InteropServices;

[StructLayout((LayoutKind)0)]
public sealed class MarshalAsAttribute : Attribute
{
	public string MarshalCookie;

	public string MarshalType;

	public Type MarshalTypeRef;

	public Type SafeArrayUserDefinedSubType;

	private UnmanagedType utype;

	public UnmanagedType ArraySubType;

	public VarEnum SafeArraySubType;

	public int SizeConst;

	public int IidParameterIndex;

	public short SizeParamIndex;

	internal MarshalAsAttribute Copy()
	{
		return null;
	}
}
