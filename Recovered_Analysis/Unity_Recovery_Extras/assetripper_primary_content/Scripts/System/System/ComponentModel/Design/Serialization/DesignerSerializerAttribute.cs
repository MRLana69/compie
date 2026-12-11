namespace System.ComponentModel.Design.Serialization;

public sealed class DesignerSerializerAttribute : Attribute
{
	private string serializerTypeName;

	private string serializerBaseTypeName;

	private string typeId;

	public override object TypeId => null;

	public DesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName)
	{
	}
}
