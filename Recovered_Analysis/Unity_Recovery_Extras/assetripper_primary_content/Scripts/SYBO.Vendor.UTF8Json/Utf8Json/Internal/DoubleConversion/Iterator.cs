namespace Utf8Json.Internal.DoubleConversion;

internal struct Iterator(byte[] buffer, int offset)
{
	private byte[] buffer = null;

	private int offset = 0;

	public byte Value => 0;

	public static Iterator operator ++(Iterator self)
	{
		return default;
	}

	public static Iterator operator +(Iterator self, int length)
	{
		return default;
	}

	public static int operator -(Iterator lhs, Iterator rhs)
	{
		return 0;
	}

	public static bool operator ==(Iterator lhs, Iterator rhs)
	{
		return false;
	}

	public static bool operator !=(Iterator lhs, Iterator rhs)
	{
		return false;
	}

	public static bool operator ==(Iterator lhs, char rhs)
	{
		return false;
	}

	public static bool operator !=(Iterator lhs, char rhs)
	{
		return false;
	}

	public static bool operator !=(Iterator lhs, byte rhs)
	{
		return false;
	}

	public static bool operator >=(Iterator lhs, char rhs)
	{
		return false;
	}

	public static bool operator <=(Iterator lhs, char rhs)
	{
		return false;
	}

	public static bool operator >(Iterator lhs, char rhs)
	{
		return false;
	}

	public static bool operator <(Iterator lhs, char rhs)
	{
		return false;
	}
}
