using System;
using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public static class IListExtensions
	{
		public static bool All<T>(this IList<T> lst, Predicate<T> predicate)
		{
			return false;
		}

		public static T FirstOrDefault<T>(this IList<T> lst)
		{
			return default;
		}

		public static T FirstOrDefault<T>(this IList<T> lst, Predicate<T> predicate)
		{
			return default;
		}

		public static T FindOrDefault<T>(this IList<T> lst, int findValue, Func<T, int> predicate)
		{
			return default;
		}

		public static T FindOrDefault<T, T2>(this IList<T> lst, T2 findValue, Func<T, T2> predicate) where T2 : class
		{
			return default;
		}

		public static bool Contains<T>(this IList<T> lst, T obj)
		{
			return false;
		}

		public static void Sort<T>(this T[] lst, Comparison<T> comparision)
		{
		}

		public static int CountElements<T>(this IList<T> lst, Predicate<T> predicate)
		{
			return 0;
		}

		public static int Sum<T>(this IList<T> lst, Func<T, int> selector)
		{
			return 0;
		}

		public static float Sum<T>(this IList<T> lst, Func<T, float> selector)
		{
			return 0f;
		}
	}
}
