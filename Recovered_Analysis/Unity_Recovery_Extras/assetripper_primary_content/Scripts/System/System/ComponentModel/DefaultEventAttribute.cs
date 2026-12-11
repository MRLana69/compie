namespace System.ComponentModel;

public sealed class DefaultEventAttribute : Attribute
{
	private readonly string name;

	public static readonly DefaultEventAttribute Default;

	public string Name => null;

	public DefaultEventAttribute(string name)
	{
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
