namespace System.ComponentModel;

public sealed class TypeDescriptionProviderAttribute : Attribute
{
	private string _typeName;

	public string TypeName => null;

	public TypeDescriptionProviderAttribute(string typeName)
	{
	}

	public TypeDescriptionProviderAttribute(Type type)
	{
	}
}
