using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection;

[Serializable]
public abstract class TypeInfo : Type, IReflectableType
{
	public virtual IEnumerable<ConstructorInfo> DeclaredConstructors => null;

	public virtual IEnumerable<FieldInfo> DeclaredFields => null;

	public virtual IEnumerable<Type> ImplementedInterfaces => null;

	[FriendAccessAllowed]
	internal TypeInfo()
	{
	}

	TypeInfo IReflectableType.GetTypeInfo()
	{
		return null;
	}

	public virtual Type AsType()
	{
		return null;
	}

	public virtual bool IsAssignableFrom(TypeInfo typeInfo)
	{
		return false;
	}

	public virtual IEnumerable<MethodInfo> GetDeclaredMethods(string name)
	{
		return null;
	}
}
