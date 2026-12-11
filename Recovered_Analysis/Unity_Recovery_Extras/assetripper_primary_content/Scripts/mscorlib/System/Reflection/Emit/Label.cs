namespace System.Reflection.Emit;

[Serializable]
public struct Label
{
	internal int label;

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
