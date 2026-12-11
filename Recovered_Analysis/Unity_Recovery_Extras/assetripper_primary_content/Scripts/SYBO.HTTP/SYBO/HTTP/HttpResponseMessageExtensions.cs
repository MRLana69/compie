using System.Net.Http;
using System.Threading.Tasks;

namespace SYBO.HTTP;

public static class HttpResponseMessageExtensions
{
	public static Task<T> ReadJson<T>(this HttpResponseMessage message, IHttpRequesterDeserializer deserializer)
	{
		return null;
	}
}
