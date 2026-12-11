using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class TypeEntry<T> : ITypeEntry, ITypedKeyRegistrator<T> where T : IJsonKey
	{
		private readonly List<ITypedKeyProvider<T>> _providers;

		public object GetFrom(string id)
		{
			return null;
		}

		public ITypedKeyRegistrator<T> Register(Func<IReadOnlyCollection<T>> listFunc)
		{
			return null;
		}

		public ITypedKeyRegistrator<T> Register(Func<Dictionary<string, T>> dicFunc)
		{
			return null;
		}
	}
}
