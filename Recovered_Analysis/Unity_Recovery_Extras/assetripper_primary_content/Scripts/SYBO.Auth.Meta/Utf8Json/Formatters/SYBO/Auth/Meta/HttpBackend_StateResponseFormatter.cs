using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class HttpBackend_StateResponseFormatter : IJsonFormatter<HttpBackend.StateResponse>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, HttpBackend.StateResponse value, IJsonFormatterResolver formatterResolver)
	{
	}

	public HttpBackend.StateResponse Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return null;
	}
}
