using System.Collections;
using SYBO.Components.Utilities;

namespace SYBO.Common
{
	public static class Retriable
	{
		public delegate Promise<V, E> PromiseMaker<V, E>(ICoroutineHandler handler);

		public delegate Promise<V, E> PromiseMakerWithoutHandler<V, E>();

		public delegate bool RetryErrorChecker<E>(E error);

		public delegate void RetryErrorLogger<E>(E error);

		public struct Config<V, E>
		{
			public int maxRetries;

			public PromiseMaker<V, E> makePromise;

			public RetryErrorChecker<E> retryErrorChecker;

			public RetryErrorLogger<E> retryErrorLogger;

			public Promise<V, E> HandleAndReturn(ICoroutineHandler handler)
			{
				return null;
			}
		}

		public const int DefaultMaxRetries = 3;

		public static Config<V, E> Make<V, E>(PromiseMaker<V, E> makePromise, RetryErrorChecker<E> retryErrorChecker, int maxRetries = 3, RetryErrorLogger<E> retryErrorLogger = null)
		{
			return default;
		}

		public static Config<V, E> Make<V, E>(PromiseMakerWithoutHandler<V, E> makePromiseWithoutHandler, RetryErrorChecker<E> retryErrorChecker, int maxRetries = 3, RetryErrorLogger<E> retryErrorLogger = null)
		{
			return default;
		}

		public static Promise<V, E> Execute<V, E>(ICoroutineHandler handler, Config<V, E> config)
		{
			return null;
		}

		private static IEnumerator DoExecute<V, E>(ICoroutineHandler handler, Deferred<V, E> deferred, Config<V, E> config)
		{
			return null;
		}
	}
}
