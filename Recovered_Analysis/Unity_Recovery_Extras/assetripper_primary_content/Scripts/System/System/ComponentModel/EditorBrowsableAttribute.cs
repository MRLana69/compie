namespace System.ComponentModel;

public sealed class EditorBrowsableAttribute : Attribute
{
	private EditorBrowsableState browsableState;

	public EditorBrowsableAttribute(EditorBrowsableState state)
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
