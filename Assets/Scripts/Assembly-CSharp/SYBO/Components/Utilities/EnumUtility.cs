using System;
using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public class EnumUtility
	{
		private static T Parse<T>(string value, T defaultValue)
		{
			return default;
		}

		public static List<T> GetEnumValues<T>()
		{
			return null;
		}

		public static List<string> GetEnumNames<T>()
		{
			return null;
		}

		public static int GetEnumIndex<T>(T instance)
		{
			return 0;
		}

		private static bool HasFlagsAttribute<T>()
		{
			return false;
		}

		private static Attribute GetFlagsAttribute<T>()
		{
			return null;
		}

		private static bool CheckFlagsAttribute<T>()
		{
			return false;
		}
	}
}
