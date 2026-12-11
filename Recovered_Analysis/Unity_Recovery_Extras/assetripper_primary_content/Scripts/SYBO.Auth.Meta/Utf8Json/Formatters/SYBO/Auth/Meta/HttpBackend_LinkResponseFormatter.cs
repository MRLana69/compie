using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class HttpBackend_LinkResponseFormatter : IJsonFormatter<HttpBackend.LinkResponse>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, HttpBackend.LinkResponse value, IJsonFormatterResolver formatterResolver)
	{
	}

	public HttpBackend.LinkResponse Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
