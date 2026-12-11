using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class AuthRefreshTokenFormatter : IJsonFormatter<AuthRefreshToken>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, AuthRefreshToken value, IJsonFormatterResolver formatterResolver)
	{
	}

	public AuthRefreshToken Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
