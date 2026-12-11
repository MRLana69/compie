namespace System.ComponentModel;

public sealed class DesignerSerializationVisibilityAttribute : Attribute
{
	public static readonly DesignerSerializationVisibilityAttribute Content;

	public static readonly DesignerSerializationVisibilityAttribute Hidden;

	public static readonly DesignerSerializationVisibilityAttribute Visible;

	public static readonly DesignerSerializationVisibilityAttribute Default;

	private DesignerSerializationVisibility visibility;

	public DesignerSerializationVisibility Visibility => DesignerSerializationVisibility.Hidden;

	public DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility visibility)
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
