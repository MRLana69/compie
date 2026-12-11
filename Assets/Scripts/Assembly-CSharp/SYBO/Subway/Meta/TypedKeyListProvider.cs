using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class TypedKeyListProvider<T> : ITypedKeyProvider<T> where T : IJsonKey
	{
		private readonly Func<IReadOnlyCollection<T>> _listFunc;

		public TypedKeyListProvider(Func<IReadOnlyCollection<T>> listFunc)
		{
		}

		protected override Dictionary<string, T> CreateCache()
		{
			return null;
		}
	}
}
