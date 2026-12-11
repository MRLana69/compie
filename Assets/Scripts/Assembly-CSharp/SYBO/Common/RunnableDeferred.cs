using System.Collections;
using SYBO.Components.Utilities;

namespace SYBO.Common
{
	public abstract class RunnableDeferred<V, E> : Deferred<V, E>
	{
		protected abstract IEnumerator Sequence();

		public void Handle(ICoroutineHandler handler)
		{
		}

		public Promise<V, E> HandleAndReturn(ICoroutineHandler handler)
		{
			return null;
		}
	}
}
