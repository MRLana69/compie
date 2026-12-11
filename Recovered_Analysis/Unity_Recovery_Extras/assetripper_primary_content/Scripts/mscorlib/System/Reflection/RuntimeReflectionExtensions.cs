using System.Collections.Generic;

namespace System.Reflection;

public static class RuntimeReflectionExtensions
{
	private static void CheckAndThrow(Type t)
	{
	}

	public static IEnumerable<PropertyInfo> GetRuntimeProperties(this Type type)
	{
		return null;
	}

	public static IEnumerable<FieldInfo> GetRuntimeFields(this Type type)
	{
		return null;
	}

	public static PropertyInfo GetRuntimeProperty(this Type type, string name)
	{
		return null;
	}

	public static MethodInfo GetRuntimeMethod(this Type type, string name, Type[] parameters)
	{
		return null;
	}
}
