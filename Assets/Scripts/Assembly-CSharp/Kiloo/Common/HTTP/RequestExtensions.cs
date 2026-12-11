using System.Collections.Generic;
using System.Text;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.HTTP
{
	public static class RequestExtensions
	{
		public const int DEFAULT_DUMP_MAX_BODY_CHARS = 1000;

		public const int DEFAULT_DUMP_MAX_HEX_LINES = 50;

		public static IRequest WithContent(this IRequest request, byte[] content, string contentType)
		{
			return null;
		}

		public static IRequest WithContent(this IRequest request, string content, string contentType = "text/plain; charset=utf-8", Encoding encoding = null)
		{
			return null;
		}

		public static IRequest WithJsonContent(this IRequest request, object jsonData, IJsonSerializer jsonSerializer)
		{
			return null;
		}

		public static IRequest WithBsonContent(this IRequest request, object jsonData, IBsonSerializer bsonSerializer)
		{
			return null;
		}

		public static IRequest WithHeaders(this IRequest request, IDictionary<string, string> headers)
		{
			return null;
		}

		public static IRequest WithHeader(this IRequest request, string key, string value)
		{
			return null;
		}

		public static IRequest WithTimeout(this IRequest request, float timeout)
		{
			return null;
		}

		public static IRequest WithKeepAlive(this IRequest request, float keepAlive)
		{
			return null;
		}

		public static IRequest WithMinBackOffTime(this IRequest request, float minBackOffTime)
		{
			return null;
		}

		public static IRequest WithMaxBackOffTime(this IRequest request, float maxBackOffTime)
		{
			return null;
		}

		public static IRequest WithIgnoreCertificateErrors(this IRequest request, bool ignoreCertificateErrors)
		{
			return null;
		}

		public static IRequest WithIgnoreContentMD5(this IRequest request, bool ignoreContentMD5)
		{
			return null;
		}

		public static IRequest WithAcceptGzip(this IRequest request, bool acceptGzip)
		{
			return null;
		}

		public static IRequest WithQueryParameter(this IRequest request, [NotNull] string name, string value)
		{
			return null;
		}

		public static IRequest ThenMakeTheRequest(this IRequest request, WebClient.SendOptions options = default(WebClient.SendOptions))
		{
			return null;
		}

		public static IRequest Send(this IRequest request, WebClient.SendOptions options = default(WebClient.SendOptions))
		{
			return null;
		}

		public static Coroutine ThenMakeTheRequestAsync(this IRequest request, WebClient.RequestCompleteHandler onComplete = null, WebClient.SendOptions options = default(WebClient.SendOptions))
		{
			return null;
		}

		public static Coroutine SendAsync(this IRequest request, WebClient.RequestCompleteHandler onComplete = null, WebClient.SendOptions options = default(WebClient.SendOptions))
		{
			return null;
		}

		public static string CreateDump(this IRequest request, RequestDumpOption options = RequestDumpOption.All, int maxBodyChars = 0, int maxHexLines = 0)
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}
	}
}
