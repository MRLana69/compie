using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public static class TypedKeyReferences
	{
		private static Dictionary<Type, ITypeEntry> _dictionary;

		public static T Get<T>(string id) where T : IJsonKey
		{
			return default;
		}

		public static ITypedKeyRegistrator<T> CreateEntry<T>() where T : IJsonKey
		{
			return null;
		}
	}
}
