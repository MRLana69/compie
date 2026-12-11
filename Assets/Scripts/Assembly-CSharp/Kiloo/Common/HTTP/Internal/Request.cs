using System;
using JetBrains.Annotations;

namespace Kiloo.Common.HTTP.Internal
{
	internal abstract class Request : IRequest
	{
		private DateTime _startTime;

		public string method { get; protected set; }

		public IResponse response { get; set; }

		public uint maxRedirectCount { get; set; }

		public Exception exception { get; set; }

		public RequestState state { get; set; }

		public bool ignoreCertificateErrors { get; set; }

		public bool ignoreContentMD5 { get; set; }

		public float timeout { get; set; }

		public float minBackOffTime { get; set; }

		public float maxBackOffTime { get; set; }

		public bool acceptGzip { get; set; }

		public Uri uri { get; set; }

		public byte[] bytes { get; set; }

		public float keepAlive { get; set; }

		public Headers headers { get; protected set; }

		public bool isFinished => false;

		public bool isSuccessful => false;

		public string statusMessage => null;

		protected Request([NotNull] string method, [NotNull] Uri uri, [CanBeNull] byte[] bytes)
		{
		}

		protected static bool IsFinalState(RequestState state)
		{
			return false;
		}

		public void CheckBackOff()
		{
		}

		public void UpdateBackOffError()
		{
		}

		public void UpdateBackOff(IResponse response)
		{
		}

		public abstract void PrepareFetchResponse();

		public abstract void FetchResponseAsync();

		public abstract void FetchResponse();

		protected void InternalPrepareFetchResponse()
		{
		}

		protected void AssertNotCanceled(string step)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
