using System;

namespace SYBO.Tower;

public class GamedataObjectIdentifier : IEquatable<GamedataObjectIdentifier>
{
	public readonly string Game;

	public readonly string Set;

	public readonly string Name;

	public readonly string File;

	public readonly string Hash;

	public GamedataObjectIdentifier(GamedataIdentifier manifestIdentifier, string name, string file, string hash)
	{
	}

	public GamedataObjectIdentifier(string game, string set, string name, string file, string hash)
	{
	}

	public override string ToString()
	{
		return null;
	}

	bool IEquatable<GamedataObjectIdentifier>.Equals(GamedataObjectIdentifier other)
	{
		return false;
	}

	public static bool Equals(GamedataObjectIdentifier a, GamedataObjectIdentifier b)
	{
		return false;
	}
}
