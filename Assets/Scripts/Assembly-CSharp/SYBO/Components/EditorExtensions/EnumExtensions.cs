using System;
using System.Collections.Generic;

namespace SYBO.Components.EditorExtensions
{
	public static class EnumExtensions
	{
		public static bool HasEnumFlag<T>(this Enum enumInstance, T entry, bool ignoreZeroValueEnum = true)
		{
			return false;
		}

		public static bool HasMatchingEnumFlags<T>(this Enum enumInstance, T enumFlag)
		{
			return false;
		}

		public static T SetEnumFlag<T>(this Enum enumInstance, T enumFlag, bool value)
		{
			return default;
		}

		public static T AddEnumFlag<T>(this Enum enumInstance, T enumFlag)
		{
			return default;
		}

		public static T RemoveEnumFlag<T>(this Enum enumInstance, T enumFlag)
		{
			return default;
		}

		public static List<T> ListEnumFlags<T>(this Enum enumInstance)
		{
			return null;
		}

		public static bool HasAnyEnumFlag<T>(this Enum enumInstance, IEnumerable<T> entries)
		{
			return false;
		}

		public static bool HasFlagsAttribute<T>(this Enum enumInstance)
		{
			return false;
		}

		private static Attribute GetFlagsAttribute<T>(this Enum enumInstance)
		{
			return null;
		}

		private static bool CheckFlagsAttribute<T>(this Enum enumInstance)
		{
			return false;
		}
	}
}
