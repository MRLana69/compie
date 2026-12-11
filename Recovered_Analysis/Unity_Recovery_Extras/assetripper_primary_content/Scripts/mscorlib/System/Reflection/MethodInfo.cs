using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class MethodInfo : MethodBase, _MethodInfo
{
	public override MemberTypes MemberType => (MemberTypes)0;

	public virtual Type ReturnType => null;

	public static bool operator ==(MethodInfo left, MethodInfo right)
	{
		return false;
	}

	public static bool operator !=(MethodInfo left, MethodInfo right)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public abstract MethodInfo GetBaseDefinition();

	public override Type[] GetGenericArguments()
	{
		return null;
	}

	public virtual MethodInfo GetGenericMethodDefinition()
	{
		return null;
	}

	public virtual MethodInfo MakeGenericMethod(params Type[] typeArguments)
	{
		return null;
	}

	public virtual Delegate CreateDelegate(Type delegateType)
	{
		return null;
	}

	public virtual Delegate CreateDelegate(Type delegateType, object target)
	{
		return null;
	}

	internal virtual MethodInfo GetBaseMethod()
	{
		return null;
	}
}
