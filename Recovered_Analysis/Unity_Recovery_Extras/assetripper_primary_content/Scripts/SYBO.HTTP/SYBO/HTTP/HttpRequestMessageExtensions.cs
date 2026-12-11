using System.Net.Http;

namespace SYBO.HTTP;

public static class HttpRequestMessageExtensions
{
	public static void Bearer(this HttpRequestMessage message, string token)
	{
	}

	public static void WriteJson<T>(this HttpRequestMessage message, IHttpRequesterSerializer serializer, T value)
	{
	}
}
