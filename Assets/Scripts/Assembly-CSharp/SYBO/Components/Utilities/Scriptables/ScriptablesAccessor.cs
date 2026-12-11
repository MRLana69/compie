using System;
using System.Reflection;
using UnityEngine;

namespace SYBO.Components.Utilities.Scriptables
{
	public static class ScriptablesAccessor
	{
		public static ScriptablesAccessorEvent OnUpdatedFields;

		public const BindingFlags PublicStaticFields = BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public;

		public static void UpdateFields(Type partialClass)
		{
		}

		public static bool CanUpdateFields(Type partialClass)
		{
			return false;
		}

		private static void PopulateFieldsOfType(Type type, FieldInfo[] fields, Func<UnityEngine.Object, FieldInfo, bool> comparator)
		{
		}

		private static void PopulateFieldOfType(Type type, FieldInfo field, UnityEngine.Object asset)
		{
		}
	}
}
