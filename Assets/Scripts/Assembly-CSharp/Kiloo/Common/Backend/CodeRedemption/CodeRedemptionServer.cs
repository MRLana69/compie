using System;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend.CodeRedemption
{
	public sealed class CodeRedemptionServer<T> : ICodeRedemptionServer<T>
	{
		private readonly Uri _baseUri;

		private readonly IJsonSerializer _jsonSerializer;

		private const string API_GET_PAYLOAD = "api/v1/code/payload?code={0}";

		private const string API_CONFIRM_PAYOUT = "api/v1/code/confirm-payout";

		private const float PROMOCODE_TIMEOUT = 10f;

		public CodeRedemptionServer([NotNull] Uri baseUri, [NotNull] IJsonSerializer jsonSerializer)
		{
		}

		public Coroutine GetPayloadAsync([NotNull] string code, [NotNull] GetPayloadCompleteHandler<T> handler)
		{
			return null;
		}

		public Coroutine PostPayoutConfirmationAsync(string code, PostPayoutConfirmationCompleteHandler handler)
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
