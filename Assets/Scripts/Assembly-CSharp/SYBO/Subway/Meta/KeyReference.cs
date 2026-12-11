using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public static class KeyReference<T> where T : IJsonKey
	{
		private static readonly Dictionary<string, T> Cache;

		private static readonly Dictionary<string, T[]> ArrayCache;

		private static readonly Dictionary<string, List<T>> ListCache;

		private static readonly Dictionary<string, Dictionary<string, T>> DictionaryCache;

		public static T Get(string id)
		{
			return default;
		}

		public static T[] GetArray(string key, string[] ids)
		{
			return null;
		}

		public static List<T> GetList(string key, string[] ids)
		{
			return null;
		}

		public static Dictionary<string, T> GetDictionary(string key, Dictionary<string, string> ids)
		{
			return null;
		}

		public static void ClearReferences()
		{
		}
	}
}
