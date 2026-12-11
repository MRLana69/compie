using System.Collections.Generic;
using JetBrains.Annotations;

namespace SYBO.Subway.Meta
{
	public abstract class ITypedKeyProvider<T> where T : IJsonKey
	{
		private Dictionary<string, T> _cache;

		public bool Get(string id, out T value)
		{
			value = default;
			return false;
		}

		[NotNull]
		protected abstract Dictionary<string, T> CreateCache();
	}
}
