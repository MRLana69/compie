using System.Runtime.InteropServices;

namespace System.Reflection;

[StructLayout((LayoutKind)0)]
public class LocalVariableInfo
{
	internal Type type;

	internal bool is_pinned;

	internal ushort position;

	public virtual int LocalIndex => 0;

	protected LocalVariableInfo()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
