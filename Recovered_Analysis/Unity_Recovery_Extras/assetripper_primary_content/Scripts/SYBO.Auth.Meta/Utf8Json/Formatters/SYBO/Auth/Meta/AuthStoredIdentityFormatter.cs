using SYBO.Auth.Meta;
using Utf8Json.Internal;

namespace Utf8Json.Formatters.SYBO.Auth.Meta;

public sealed class AuthStoredIdentityFormatter : IJsonFormatter<AuthStoredIdentity>
{
	private readonly AutomataDictionary ____keyMapping;

	private readonly byte[][] ____stringByteKeys;

	public void Serialize(ref JsonWriter writer, AuthStoredIdentity value, IJsonFormatterResolver formatterResolver)
	{
	}

	public AuthStoredIdentity Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
	{
		return default;
	}
}
