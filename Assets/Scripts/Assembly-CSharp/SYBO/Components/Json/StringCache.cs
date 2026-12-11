using System;
using System.Collections.Generic;

namespace SYBO.Components.Json
{
	public class StringCache
	{
		public class KeyWrapper : IComparable<KeyWrapper>, IEquatable<KeyWrapper>
		{
			public long Value;

			int IComparable<KeyWrapper>.CompareTo(KeyWrapper other)
			{
				return 0;
			}

			public bool Equals(KeyWrapper other)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		public Dictionary<KeyWrapper, StringCache> _subNodes;

		private string _value;

		public int counter;

		[ThreadStatic]
		private static StringCacheStringTokenBuilder _stringKeyConverter;

		[ThreadStatic]
		private static KeyWrapper _lookupWrapper;

		public string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private static StringCacheStringTokenBuilder GetStringKeyConverter()
		{
			return null;
		}

		public void Add(string data)
		{
		}

		public string GetValue(string key)
		{
			return null;
		}

		private StringCache GetOrCreate(long key)
		{
			return null;
		}

		public StringCache Get(long key)
		{
			return null;
		}
	}
}
