namespace System.ComponentModel;

public sealed class DesignerCategoryAttribute : Attribute
{
	private string category;

	private string typeId;

	public static readonly DesignerCategoryAttribute Component;

	public static readonly DesignerCategoryAttribute Default;

	public static readonly DesignerCategoryAttribute Form;

	public static readonly DesignerCategoryAttribute Generic;

	public string Category => null;

	public override object TypeId => null;

	public DesignerCategoryAttribute()
	{
	}

	public DesignerCategoryAttribute(string category)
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
