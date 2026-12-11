using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class HttpBackend_UserResponseFormatter : IJsonFormatter<HttpBackend.UserResponse>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, HttpBackend.UserResponse value, IJsonFormatterResolver formatterResolver)
	{
	}

	public HttpBackend.UserResponse Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
