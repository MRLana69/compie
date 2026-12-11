using System.Collections;
using JetBrains.Annotations;
using Kiloo.Common.HTTP;
using UnityEngine;

namespace Kiloo.Common.Backend.Authentication
{
	public static class KilooAuthRequestExtensions
	{
		private const string AUTHORIZATION_HEADER = "Authorization";

		private const string AUTHORIZATION_FORMAT = "KilooAuth AccessToken=\"{0}\"";

		public static IRequest WithKilooAuth([NotNull] this IRequest request, [NotNull] IKilooAuth kilooAuth)
		{
			return null;
		}

		public static void SendAuthenticated([NotNull] this IRequest request, IKilooAuth kilooAuth, WebClient.SendOptions options = default(WebClient.SendOptions))
		{
		}

		public static Coroutine SendAuthenticatedAsync([NotNull] this IRequest request, [NotNull] IKilooAuth kilooAuth, WebClient.RequestCompleteHandler onComplete = null, WebClient.SendOptions options = default(WebClient.SendOptions))
		{
			return null;
		}

		public static bool IsAuthenticationErrorResponse(this IRequest request)
		{
			return false;
		}

		private static IEnumerator SendAuthenticatedAsyncCoroutine(IRequest request, IKilooAuth kilooAuth, WebClient.RequestCompleteHandler onComplete, WebClient.SendOptions options)
		{
			return null;
		}

		private static void Log(string msg)
		{
		}
	}
}
