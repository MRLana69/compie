namespace System.Security.Cryptography;

public struct HashAlgorithmName : IEquatable<HashAlgorithmName>
{
	private readonly string _name = null;

	public static HashAlgorithmName MD5 => default;

	public static HashAlgorithmName SHA1 => default;

	public static HashAlgorithmName SHA256 => default;

	public static HashAlgorithmName SHA384 => default;

	public static HashAlgorithmName SHA512 => default;

	public string Name => null;

	public HashAlgorithmName(string name)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(HashAlgorithmName other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(HashAlgorithmName left, HashAlgorithmName right)
	{
		return false;
	}

	public static bool operator !=(HashAlgorithmName left, HashAlgorithmName right)
	{
		return false;
	}
}
