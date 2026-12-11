using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.HTTP
{
	public static class WebClient
	{
		public struct SendOptions
		{
			public bool disableCache;

			public bool useCacheOnError;

			public float simulatedRequestLatency;

			public IList<SimulatedRequestResult> simulatedRequestResults;

			public int debugOutputLimit;
		}

		public delegate void RequestCompleteHandler(IRequest request, bool isFromCache);

		private class CacheInfo
		{
			public bool expired;

			public CacheMetaData metadata;

			public string filename;

			public string metaFilename;
		}

		[Flags]
		public enum ClearCacheFlags
		{
			All = 1,
			Expired = 2,
			Old = 4
		}

		private class CacheMetaData
		{
			public DateTime timestamp;

			public Headers requestHeaders;

			public Headers responseHeaders;
		}

		public const string META_DATA_SUFFIX = ".metadata";

		public const string KILOO_DEVICE_TIME_HEADER = "Kiloo-Device-Time";

		private static string _cachePath;

		private static readonly string[] _cachedHeadersToUpdate;

		public static float defaultSimulatedRequestLatency;

		public static IList<SimulatedRequestResult> defaultSimulatedRequestResults;

		private static System.Random _random;

		public static float timeout { get; set; }

		public static string cachePath => null;

		[Pure]
		public static Uri AddQueryParametersToUri(Uri uri, IEnumerable<KeyValuePair<string, string>> queryParameters)
		{
			return null;
		}

		public static Uri AddQueryParametersToUri(string uri, IEnumerable<KeyValuePair<string, string>> queryParameters)
		{
			return null;
		}

		public static IRequest CreatePost(Uri uri, IEnumerable<KeyValuePair<string, string>> queryParameters = null)
		{
			return null;
		}

		public static IRequest CreateGet(Uri uri, IEnumerable<KeyValuePair<string, string>> queryParameters = null)
		{
			return null;
		}

		public static IRequest CreatePut(Uri uri, IEnumerable<KeyValuePair<string, string>> queryParameters = null)
		{
			return null;
		}

		public static IRequest CreateDelete(Uri uri, IEnumerable<KeyValuePair<string, string>> queryParameters = null)
		{
			return null;
		}

		[Obsolete]
		public static Coroutine RequestAsync(IRequest request, RequestCompleteHandler onComplete = null, SendOptions options = default(SendOptions))
		{
			return null;
		}

		public static Coroutine SendRequestAsync(IRequest request, RequestCompleteHandler onComplete = null, SendOptions options = default(SendOptions))
		{
			return null;
		}

		[Obsolete]
		public static IRequest Request(IRequest request, SendOptions options)
		{
			return null;
		}

		public static IRequest SendRequest(IRequest request, SendOptions options = default(SendOptions))
		{
			return null;
		}

		private static void PrepareRequest(IRequest request)
		{
		}

		private static IEnumerator SendRequestCoroutine(this IRequest request, RequestCompleteHandler onComplete, SendOptions options)
		{
			return null;
		}

		private static CacheInfo HandleCacheBeforeRequest(IRequest request)
		{
			return null;
		}

		private static void HandleCacheAfterRequest(IRequest request, CacheInfo cacheInfo, bool useCacheOnError)
		{
		}

		private static void UpdateCachedHeaders(Headers cached, Headers updated)
		{
		}

		public static void ClearCache(ClearCacheFlags flags, float olderThanSeconds)
		{
		}

		private static void SaveCacheMetaData(string file, CacheMetaData metadata)
		{
		}

		private static CacheMetaData LoadCacheMetaData(string file)
		{
			return null;
		}

		private static void SaveCacheContents(string file, byte[] bytes)
		{
		}

		private static byte[] LoadCacheContents(string file)
		{
			return null;
		}

		[Obsolete]
		public static void CloseExpiredIdleConnections()
		{
		}

		[Obsolete]
		public static void CloseIdleConnectionsToHost(string host)
		{
		}

		[Obsolete]
		public static void CloseIdleConnections()
		{
		}

		private static void ApplyDefaultSimulationParameters(ref SendOptions options)
		{
		}

		private static float GetSimulatedRequestResponseChanceTotal(IList<SimulatedRequestResult> simulatedRequestResults)
		{
			return 0f;
		}

		private static SimulatedRequestResult GetRandomSimulatedRequestResult(IList<SimulatedRequestResult> simulatedRequestResults)
		{
			return null;
		}

		private static void DoSimulation(IRequest request, ref Action applySimulationToRequest, ref float waitTimeBeforeApply, float simulatedRequestLatency, IList<SimulatedRequestResult> simulatedRequestResults)
		{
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
