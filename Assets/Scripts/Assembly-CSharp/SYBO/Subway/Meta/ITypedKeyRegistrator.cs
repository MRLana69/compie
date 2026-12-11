using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public interface ITypedKeyRegistrator<T>
	{
		ITypedKeyRegistrator<T> Register(Func<IReadOnlyCollection<T>> listFunc);

		ITypedKeyRegistrator<T> Register(Func<Dictionary<string, T>> dicFunc);
	}
}
