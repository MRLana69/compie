using Kiloo.Common.HTTP;

namespace Kiloo.Common.Serialization
{
	public static class KilooSerializerHTTPExtensions
	{
		public static IRequest WithJsonContent(this IRequest request, object jsonData)
		{
			return null;
		}

		public static bool TryParseJson<T>(this IResponse response, out T result)
		{
			result = default;
			return false;
		}

		public static T ParseJson<T>(this IResponse response)
		{
			return default;
		}
	}
}
