using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.HTTP
{
	public static class ResponseExtensions
	{
		public static bool IsJson(this IResponse response)
		{
			return false;
		}

		public static bool IsBson(this IResponse response)
		{
			return false;
		}

		public static bool IsTexture(this IResponse response)
		{
			return false;
		}

		[CanBeNull]
		public static Texture2D AsTexture(this IResponse response)
		{
			return null;
		}

		[CanBeNull]
		public static string AsString(this IResponse response)
		{
			return null;
		}

		public static bool TryParseJson<T>(this IResponse response, out T result, IJsonSerializer jsonSerializer)
		{
			result = default;
			return false;
		}

		public static T ParseJson<T>(this IResponse response, IJsonSerializer jsonSerializer)
		{
			return default;
		}

		public static bool TryParseBson<T>(this IResponse response, out T result, IBsonSerializer bsonSerializer)
		{
			result = default;
			return false;
		}

		public static T ParseBson<T>(this IResponse response, IBsonSerializer bsonSerializer)
		{
			return default;
		}
	}
}
