using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class TypedKeyDictionaryProvider<T> : ITypedKeyProvider<T> where T : IJsonKey
	{
		private readonly Func<Dictionary<string, T>> _dicFunc;

		public TypedKeyDictionaryProvider(Func<Dictionary<string, T>> dicFunc)
		{
		}

		protected override Dictionary<string, T> CreateCache()
		{
			return null;
		}
	}
}
