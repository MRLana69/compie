using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
public class ParameterInfo : ICustomAttributeProvider, IObjectReference, _ParameterInfo
{
	protected Type ClassImpl;

	protected object DefaultValueImpl;

	protected MemberInfo MemberImpl;

	protected string NameImpl;

	protected int PositionImpl;

	protected ParameterAttributes AttrsImpl;

	internal MarshalAsAttribute marshalAs;

	public virtual Type ParameterType => null;

	public virtual ParameterAttributes Attributes => ParameterAttributes.None;

	public bool IsIn => false;

	public bool IsOptional => false;

	public bool IsOut => false;

	public bool IsRetval => false;

	public virtual MemberInfo Member => null;

	public virtual string Name => null;

	public virtual int Position => 0;

	public virtual object DefaultValue => null;

	protected ParameterInfo()
	{
	}

	public override string ToString()
	{
		return null;
	}

	internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization)
	{
	}

	internal object[] GetPseudoCustomAttributes()
	{
		return null;
	}

	internal object GetDefaultValueImpl()
	{
		return null;
	}

	public virtual object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public object GetRealObject(StreamingContext context)
	{
		return null;
	}

	public virtual bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member)
	{
		return null;
	}
}
