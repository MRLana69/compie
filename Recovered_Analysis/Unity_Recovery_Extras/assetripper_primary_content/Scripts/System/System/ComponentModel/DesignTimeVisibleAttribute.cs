namespace System.ComponentModel;

public sealed class DesignTimeVisibleAttribute : Attribute
{
	private bool visible;

	public static readonly DesignTimeVisibleAttribute Yes;

	public static readonly DesignTimeVisibleAttribute No;

	public static readonly DesignTimeVisibleAttribute Default;

	public bool Visible => false;

	public DesignTimeVisibleAttribute(bool visible)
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
