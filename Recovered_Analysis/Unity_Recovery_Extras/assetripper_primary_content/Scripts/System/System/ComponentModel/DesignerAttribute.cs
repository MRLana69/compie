namespace System.ComponentModel;

public sealed class DesignerAttribute : Attribute
{
	private readonly string designerTypeName;

	private readonly string designerBaseTypeName;

	private string typeId;

	public override object TypeId => null;

	public DesignerAttribute(string designerTypeName, Type designerBaseType)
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
