using System;
using System.Collections.Generic;

namespace SYBO.Components.Json
{
	public class JsonObjectStore
	{
		private class JsonObjectStoreTypeEntry
		{
			private Dictionary<string, object> _storedObjects;

			public Type StoreType;

			public object Get(string key)
			{
				return null;
			}

			public void Add(string key, object obj)
			{
			}

			public bool Contains(string key)
			{
				return false;
			}

			public JsonObjectStoreTypeEntry Duplicate()
			{
				return null;
			}
		}

		private Dictionary<Type, JsonObjectStoreTypeEntry> _types;

		public T Get<T>(object key)
		{
			return default;
		}

		public object Get(Type type, object key)
		{
			return null;
		}

		public void Set<T>(object key, T obj)
		{
		}

		public void Set(Type type, object key, object obj)
		{
		}

		public bool HasObject(Type type, object key)
		{
			return false;
		}

		public JsonObjectStore Duplicate()
		{
			return null;
		}
	}
}
