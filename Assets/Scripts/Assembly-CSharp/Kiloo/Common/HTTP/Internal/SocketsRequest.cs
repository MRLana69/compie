using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.HTTP.Internal
{
	[Obsolete]
	internal class SocketsRequest : Request
	{
		public const string PROTOCOL = "HTTP/1.1";

		private const string EOL = "\r\n";

		private bool useSsl => false;

		public SocketsRequest([NotNull] string method, [NotNull] Uri uri, [CanBeNull] byte[] bytes)
			: base(null, null, null)
		{
		}

		public override void PrepareFetchResponse()
		{
		}

		public override void FetchResponseAsync()
		{
		}

		public override void FetchResponse()
		{
		}

		private bool RedirectCheck(IResponse response)
		{
			return false;
		}

		private IResponse InternalFetchResponse()
		{
			return null;
		}

		private void WriteToStream(Stream outputStream)
		{
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
