using System;

namespace SYBO.Tower;

public class ClientIdentifier : IEquatable<ClientIdentifier>
{
	public readonly string Game;

	public readonly string Version;

	public readonly string Platform;

	public readonly string Secret;

	public readonly string Variant;

	public bool IsVariant => false;

	public ClientIdentifier(string game, string version, string platform, string secret, string variant = "default")
	{
	}

	public override string ToString()
	{
		return null;
	}

	public bool Equals(ClientIdentifier other)
	{
		return false;
	}

	public ClientIdentifier WithVariant(string variant)
	{
		return null;
	}

	public ClientIdentifier WithoutVariant()
	{
		return null;
	}

	public static bool Equals(ClientIdentifier a, ClientIdentifier b)
	{
		return false;
	}
}
