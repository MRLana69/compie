using System;
using System.Collections.Generic;
using System.Reflection;

namespace SYBO.Components.Utilities
{
	public static class SubTypeReflector
	{
		public static List<Type> GetSubTypes<T>() where T : class
		{
			return null;
		}

		public static List<Type> GetSubTypes(Type typeT)
		{
			return null;
		}

		private static bool IsUnwantedAssembly(Assembly assembly)
		{
			return false;
		}

		private static bool IsCorrectType(Type type, Type typeT)
		{
			return false;
		}

		private static bool IsSubclassOfGenericType(Type type, Type genericType)
		{
			return false;
		}
	}
}
