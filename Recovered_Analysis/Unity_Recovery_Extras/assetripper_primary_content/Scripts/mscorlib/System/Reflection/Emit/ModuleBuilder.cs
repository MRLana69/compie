namespace System.Reflection.Emit;

public abstract class ModuleBuilder : Module
{
	public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent, Type[] interfaces)
	{
		return null;
	}
}
