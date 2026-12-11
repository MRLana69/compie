using System;
using System.Collections.Generic;
using System.Reflection;

namespace Utf8Json.Internal;

internal static class ReflectionExtensions
{
	public static bool IsNullable(this TypeInfo type)
	{
		return false;
	}

	public static bool IsAnonymous(this TypeInfo type)
	{
		return false;
	}

	public static IEnumerable<PropertyInfo> GetAllProperties(this Type type)
	{
		return null;
	}

	private static IEnumerable<PropertyInfo> GetAllPropertiesCore(Type type, HashSet<string> nameCheck)
	{
		return null;
	}

	public static IEnumerable<FieldInfo> GetAllFields(this Type type)
	{
		return null;
	}

	private static IEnumerable<FieldInfo> GetAllFieldsCore(Type type, HashSet<string> nameCheck)
	{
		return null;
	}
}
