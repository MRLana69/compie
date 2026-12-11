using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class AuthUserLinkFormatter : IJsonFormatter<AuthUserLink>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, AuthUserLink value, IJsonFormatterResolver formatterResolver)
	{
	}

	public AuthUserLink Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
