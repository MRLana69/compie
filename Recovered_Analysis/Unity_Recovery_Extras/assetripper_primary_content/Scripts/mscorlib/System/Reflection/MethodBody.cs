using System.Runtime.InteropServices;

namespace System.Reflection;

[StructLayout((LayoutKind)0)]
public class MethodBody
{
	private ExceptionHandlingClause[] clauses;

	private LocalVariableInfo[] locals;

	private byte[] il;

	private bool init_locals;

	private int sig_token;

	private int max_stack;

	protected MethodBody()
	{
	}

	public virtual byte[] GetILAsByteArray()
	{
		return null;
	}
}
