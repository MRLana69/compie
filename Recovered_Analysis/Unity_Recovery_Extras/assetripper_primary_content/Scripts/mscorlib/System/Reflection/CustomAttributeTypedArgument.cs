namespace System.Reflection;

[Serializable]
public struct CustomAttributeTypedArgument(Type argumentType, object value)
{
	private Type argumentType = null;

	private object value = null;

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
