using System;

namespace SYBO.Tower;

public class GamedataIdentifier : IEquatable<GamedataIdentifier>
{
	public readonly string Game;

	public readonly string Key;

	public static GamedataIdentifier Empty => null;

	public GamedataIdentifier(string game, string key)
	{
	}

	public override string ToString()
	{
		return null;
	}

	bool IEquatable<GamedataIdentifier>.Equals(GamedataIdentifier other)
	{
		return false;
	}

	public static bool Equals(GamedataIdentifier a, GamedataIdentifier b)
	{
		return false;
	}

	public static bool IsNullOrEmpty(GamedataIdentifier a)
	{
		return false;
	}
}
