using System;
using System.Collections.Generic;
using System.Reflection;

namespace SYBO.Components.Utilities
{
	public static class ReflectionWrapper
	{
		public static IEnumerable<object> GetCustomAttributes(MemberInfo type, bool inherit)
		{
			return null;
		}

		public static bool HasCustomAttributes(MemberInfo type, bool inherit)
		{
			return false;
		}

		public static bool HasCustomAttributes(Type type, bool inherit)
		{
			return false;
		}

		public static bool IsAttributeDefined(MemberInfo member, Type attributeType)
		{
			return false;
		}

		public static Attribute GetCustomAttribute(MemberInfo type, Type attributeType)
		{
			return null;
		}

		public static Attribute GetCustomAttribute(Type type, Type attributeType)
		{
			return null;
		}

		public static MethodInfo GetMethod(Type type, string methodName, BindingFlags bindingFlags)
		{
			return null;
		}

		public static ConstructorInfo GetConstructor(Type type)
		{
			return null;
		}

		public static ConstructorInfo GetConstructor(Type type, Type[] types)
		{
			return null;
		}

		public static ConstructorInfo[] GetConstructors(Type type, BindingFlags bindingFlags)
		{
			return null;
		}

		public static object GetUninitializedObject(Type type)
		{
			return null;
		}

		public static IEnumerable<Type> GetDerivedTypes(Type parentType)
		{
			return null;
		}

		public static IEnumerable<Type> GetTypesWithAttribute(Type attributeType)
		{
			return null;
		}

		public static bool DerivesFrom(Type type, Type parentType)
		{
			return false;
		}

		public static bool IsDerivedOrEqual(Type a, Type b)
		{
			return false;
		}

		public static FieldInfo[] GetFields(Type type, BindingFlags bindingFlags)
		{
			return null;
		}

		public static FieldInfo[] GetFieldsForTree(Type type, BindingFlags bindingFlags)
		{
			return null;
		}

		public static Type GetInterface(Type type, Type interfaceType)
		{
			return null;
		}

		public static Type[] GetGenericArguments(Type type)
		{
			return null;
		}

		public static bool IsPrimitive(Type type)
		{
			return false;
		}

		public static bool IsNullablePrimitive(Type type)
		{
			return false;
		}

		public static bool IsGenericType(Type type)
		{
			return false;
		}

		public static bool IsAbstract(Type type)
		{
			return false;
		}

		public static bool IsValueType(Type type)
		{
			return false;
		}

		public static bool IsEnum(Type type)
		{
			return false;
		}

		public static bool IsCompilerGenerated(Type type)
		{
			return false;
		}

		public static Assembly GetAssembly(Type type)
		{
			return null;
		}

		public static Type[] GetTypes(Assembly assembly)
		{
			return null;
		}

		internal static Type GetBaseType(Type type)
		{
			return null;
		}

		private static void GetFieldsForTreeIntoSet(Type type, BindingFlags bindingFlags, Dictionary<IntPtr, FieldInfo> resultSet)
		{
		}
	}
}
