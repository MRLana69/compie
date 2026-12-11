using System.Collections;

namespace SYBO.Common
{
	public class WaitForPromise : IEnumerator
	{
		protected IPromise[] promises;

		public object Current => null;

		public WaitForPromise(params IPromise[] promises)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}
}
