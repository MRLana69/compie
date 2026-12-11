namespace System.ComponentModel;

public sealed class DesignOnlyAttribute : Attribute
{
	private bool isDesignOnly;

	public static readonly DesignOnlyAttribute Yes;

	public static readonly DesignOnlyAttribute No;

	public static readonly DesignOnlyAttribute Default;

	public bool IsDesignOnly => false;

	public DesignOnlyAttribute(bool isDesignOnly)
	{
	}

	public override bool IsDefaultAttribute()
	{
		return false;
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
