using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class HttpBackend_RefreshRequestFormatter : IJsonFormatter<HttpBackend.RefreshRequest>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, HttpBackend.RefreshRequest value, IJsonFormatterResolver formatterResolver)
	{
	}

	public HttpBackend.RefreshRequest Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
