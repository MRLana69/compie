using System;

namespace SYBO.Common
{
	public interface Promise<V, E> : IPromise
	{
		V Value { get; }

		E Error { get; }

		void Then(Action<Promise<V, E>> handler);
	}
}
