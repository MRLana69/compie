using System;
using System.Collections.Generic;
using Kiloo.Common.HTTP;

namespace Kiloo.Common.Backend
{
	public static class KilooWebClient
	{
		private const string TAGS_PLAYERPREFS_KEY = "kiloowebclient_tags";

		private static Dictionary<string, string> _clientInfoHeaders;

		private static IDictionary<string, object> _tags;

		public static float defaultRequestTimeout { get; set; }

		public static float defaultKeepAlive { get; set; }

		public static float defaultMinBackOffTime { get; set; }

		public static float defaultMaxBackOffTime { get; set; }

		static KilooWebClient()
		{
		}

		public static void InitAutomatically(string appId)
		{
		}

		public static void InitWithClientInfo(string appId, string appVersion, string platformId, string deviceModel, string osId, string osVersion, string deviceLanguage, string deviceCountry, float deviceTimeZone)
		{
		}

		public static IRequest CreatePost(Uri uri)
		{
			return null;
		}

		public static IRequest CreateGet(Uri uri)
		{
			return null;
		}

		public static IRequest CreatePut(Uri uri)
		{
			return null;
		}

		public static IRequest CreateDelete(Uri uri)
		{
			return null;
		}

		public static IRequest WithKilooAntiCheat(this IRequest request)
		{
			return null;
		}

		public static IRequest WithKilooDeviceId(this IRequest request)
		{
			return null;
		}

		public static IRequest WithKilooTags(this IRequest request)
		{
			return null;
		}

		public static bool HasTag(string tag)
		{
			return false;
		}

		public static string GetTags()
		{
			return null;
		}

		public static void AddTags(params string[] tags)
		{
		}

		public static void RemoveTags(params string[] tags)
		{
		}

		private static IRequest CreateRequest(string method, Uri uri)
		{
			return null;
		}

		private static void GetLanguageAndCountry(out string language, out string country)
		{
			language = null;
			country = null;
		}

		private static string GetOsIdentifier()
		{
			return null;
		}

		private static string GetOsVersion()
		{
			return null;
		}

		private static bool IsKindleDevice()
		{
			return false;
		}

		private static string GetPlatformIdentifier()
		{
			return null;
		}

		private static IDictionary<string, object> LoadTags()
		{
			return null;
		}

		private static void SaveTags()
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
