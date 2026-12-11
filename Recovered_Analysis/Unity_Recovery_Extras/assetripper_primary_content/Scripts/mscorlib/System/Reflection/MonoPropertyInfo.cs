namespace System.Reflection;

internal struct MonoPropertyInfo
{
	public Type parent;

	public Type declaring_type;

	public string name;

	public MethodInfo get_method;

	public MethodInfo set_method;

	public PropertyAttributes attrs;

	internal static void get_property_info(MonoProperty prop, ref MonoPropertyInfo info, PInfo req_info)
	{
	}

	internal static Type[] GetTypeModifiers(MonoProperty prop, bool optional)
	{
		return null;
	}

	internal static object get_default_value(MonoProperty prop)
	{
		return null;
	}
}
