namespace System.ComponentModel.Design.Serialization;

[Obsolete]
public sealed class RootDesignerSerializerAttribute : Attribute
{
	private bool reloadable;

	private string serializerTypeName;

	private string serializerBaseTypeName;

	private string typeId;

	public override object TypeId => null;

	public RootDesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName, bool reloadable)
	{
	}
}
