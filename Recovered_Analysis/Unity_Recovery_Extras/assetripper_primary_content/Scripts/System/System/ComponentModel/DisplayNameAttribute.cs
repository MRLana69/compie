namespace System.ComponentModel;

public class DisplayNameAttribute : Attribute
{
	public static readonly DisplayNameAttribute Default;

	private string _displayName;

	public virtual string DisplayName => null;

	protected string DisplayNameValue => null;

	public DisplayNameAttribute()
	{
	}

	public DisplayNameAttribute(string displayName)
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

	public override bool IsDefaultAttribute()
	{
		return false;
	}
}
