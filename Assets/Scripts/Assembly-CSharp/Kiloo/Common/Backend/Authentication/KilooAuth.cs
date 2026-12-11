using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Kiloo.Common.HTTP;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend.Authentication
{
	public sealed class KilooAuth : IKilooAuth
	{
		public delegate void DetachPlatformsCompleteHandler(bool success, Error error);

		public class TempCode
		{
			public string code;

			public DateTimeOffset expires;
		}

		public delegate void GenerateTemporaryCodeCompleteHandler(TempCode tempCode, Error error);

		private struct PersistentAuthData
		{
			public string loginToken;

			public KilooAuthState state;

			public DateTime expires;

			public string kilooId;

			public string kilooTag;

			public Dictionary<string, string> signatures;
		}

		[UsedImplicitly]
		private class AccessTokenResult
		{
			public string accessToken;

			public string kilooId;

			public string kilooTag;

			public DateTime expires;
		}

		public const string STORAGE_KEY = "kilooauth";

		public const string KILOO_ID_KEY = "kilooId";

		public const string TEMPORARY_CODE_KEY = "temporaryCode";

		private const float TIME_TOLERANCE = 60f;

		private const string API_CREATE = "api/v3/user/create";

		private const string API_LOGIN = "api/v3/user/login";

		private const string API_DETACH = "api/v3/user/detach";

		private const string API_GENERATE_TEMPORARY_CODE = "api/v3/user/generatetemporarycode";

		private readonly Uri _baseUri;

		private readonly IStorage _storage;

		private readonly IJsonSerializer _jsonSerializer;

		private readonly Dictionary<string, IKilooAuthPlatform> _platforms;

		private PersistentAuthData _data;

		public string temporaryCode { get; set; }

		public string kilooTag => null;

		public string accessToken => null;

		public KilooAuthState state
		{
			get
			{
				return KilooAuthState.None;
			}
			private set
			{
			}
		}

		public bool allowAnonymous { get; set; }

		public IEnumerable<IKilooAuthPlatform> platforms => null;

		public KilooAuth([NotNull] Uri baseUri, [NotNull] IStorage storage, bool allowAnonymous, IJsonSerializer jsonSerializer, params IKilooAuthPlatform[] platforms)
		{
		}

		public KilooAuth([NotNull] Uri baseUri, [NotNull] IStorage storage, bool allowAnonymous, [NotNull] IJsonSerializer jsonSerializer, IEnumerable<IKilooAuthPlatform> platforms)
		{
		}

		public Coroutine AuthenticateAsync(AuthenticateCompleteHandler completeHandler = null)
		{
			return null;
		}

		public void Invalidate()
		{
		}

		public void AddPlatform(IKilooAuthPlatform platform)
		{
		}

		public void RemovePlatform(string platformKey)
		{
		}

		public bool HasPlatform(string platformKey)
		{
			return false;
		}

		public Coroutine DetachPlatformsAsync(string[] platformsToDetach, DetachPlatformsCompleteHandler completeHandler = null)
		{
			return null;
		}

		public Coroutine GenerateTemporaryCodeAsync(GenerateTemporaryCodeCompleteHandler completeHandler = null)
		{
			return null;
		}

		public void Reset()
		{
		}

		private bool CanAuthenticate()
		{
			return false;
		}

		private bool IsCachedTokenValid()
		{
			return false;
		}

		private Dictionary<string, object> BuildAuthenticationRequestContent(out Dictionary<string, string> signatures)
		{
			signatures = null;
			return null;
		}

		private Error HandleAuthenticationResult(IRequest request, Dictionary<string, string> signatures)
		{
			return null;
		}

		private IEnumerator AuthenticateCoroutine(AuthenticateCompleteHandler completeHandler)
		{
			return null;
		}

		private IEnumerator DetachPlatformsCoroutine(string[] platformsToDetach, DetachPlatformsCompleteHandler completeHandler)
		{
			return null;
		}

		private IEnumerator GenerateTemporaryCodeCoroutine(GenerateTemporaryCodeCompleteHandler completeHandler)
		{
			return null;
		}

		private void Load()
		{
		}

		private void Save()
		{
		}

		private string GetAuthenticatedSignature(string platformName)
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
