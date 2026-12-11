using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class AuthIdentityTokenFormatter : IJsonFormatter<AuthIdentityToken>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, AuthIdentityToken value, IJsonFormatterResolver formatterResolver)
	{
	}

	public AuthIdentityToken Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
