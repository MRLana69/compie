namespace System.Threading;

internal class AtomicBoolean
{
	private int flag;

	public bool TryRelaxedSet()
	{
		return false;
	}

	public bool Exchange(bool newVal)
	{
		return false;
	}

	public bool Equals(AtomicBoolean rhs)
	{
		return false;
	}

	public override bool Equals(object rhs)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
