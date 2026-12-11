using System;
using System.Collections.Generic;

namespace Kiloo.Common.Extensions
{
	public static class CollectionExtensions
	{
		public static void AddSorted<T>(this List<T> list, T item) where T : IComparable<T>
		{
		}

		public static T GetRandomElement<T>(this IEnumerable<T> sequence)
		{
			return default;
		}

		public static T GetRandomElement<T>(this IList<T> list)
		{
			return default;
		}

		public static void Shuffle<T>(this IList<T> list)
		{
		}

		public static void Shuffle<T>(this IList<T> list, int seed)
		{
		}

		public static void SwitchPlaces<T>(this IList<T> arr, int i, int j)
		{
		}

		public static IList<T> Clone<T>(this IList<T> listToClone) where T : ICloneable
		{
			return null;
		}

		public static Dictionary<T, U> ToDictionary<T, U>(this List<KeyValuePair<T, U>> keyvalueList)
		{
			return null;
		}

		public static List<KeyValuePair<T, U>> ToKeyValueList<T, U>(this Dictionary<T, U> dictionary)
		{
			return null;
		}

		public static bool ValidIndex<T>(this IList<T> l, int index)
		{
			return false;
		}

		public static bool AddDistinct<T>(this IList<T> list, T value)
		{
			return false;
		}

		private static bool AddDistinct<T>(this IList<T> list, T value, IEqualityComparer<T> comparer)
		{
			return false;
		}

		private static bool ContainsValue<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
		{
			return false;
		}

		public static bool AddRangeDistinct<T>(this IList<T> list, IEnumerable<T> values)
		{
			return false;
		}

		public static bool AddRangeDistinct<T>(this IList<T> list, IEnumerable<T> values, IEqualityComparer<T> comparer)
		{
			return false;
		}

		public static bool TryGetValueNotNull<T, U>(this IDictionary<T, U> dict, T key, out U obj)
		{
			obj = default;
			return false;
		}

		public static bool TryGetValueNotNullOrEmpty<T>(this IDictionary<T, string> dict, T key, out string obj)
		{
			obj = null;
			return false;
		}

		public static void AddOrSet<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
		{
		}

		public static void RemoveWhere<TKey, TValue>(this IDictionary<TKey, TValue> dict, Func<KeyValuePair<TKey, TValue>, bool> predicate)
		{
		}
	}
}
