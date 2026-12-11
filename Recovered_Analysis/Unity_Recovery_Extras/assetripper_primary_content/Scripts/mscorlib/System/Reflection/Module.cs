using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
public abstract class Module : ISerializable, ICustomAttributeProvider, _Module
{
	public static readonly TypeFilter FilterTypeName;

	public static readonly TypeFilter FilterTypeNameIgnoreCase;

	internal IntPtr _impl;

	internal Assembly assembly;

	internal string fqname;

	internal string name;

	internal string scopename;

	internal bool is_resource;

	internal int token;

	private const BindingFlags defaultBindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

	public virtual Assembly Assembly => null;

	public virtual string ScopeName => null;

	public virtual Guid ModuleVersionId => default;

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}

	internal virtual Guid GetModuleVersionId()
	{
		return default;
	}

	private static bool filter_by_type_name(Type m, object filterCriteria)
	{
		return false;
	}

	private static bool filter_by_type_name_ignore_case(Type m, object filterCriteria)
	{
		return false;
	}

	private string GetGuidInternal()
	{
		return null;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(Module left, Module right)
	{
		return false;
	}

	private static Exception CreateNIE()
	{
		return null;
	}

	public virtual bool IsResource()
	{
		return false;
	}

	public virtual object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public virtual bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}
}
