using System;
using System.Collections.Generic;

namespace SYBO.Common
{
	public class Context<TBase> where TBase : class
	{
		private Dictionary<Type, TBase> _storage;

		public T Get<T>() where T : class, TBase
		{
			return null;
		}

		public void Set<T>(T value) where T : TBase
		{
		}

		public bool TryGet<T>(out T data) where T : class, TBase
		{
			data = null;
			return false;
		}

		public T GetOrCreate<T>(Func<T> createFunc) where T : class, TBase
		{
			return null;
		}

		public T GetOrDefault<T>() where T : class, TBase
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
