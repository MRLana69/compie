namespace System.ComponentModel;

public sealed class ProvidePropertyAttribute : Attribute
{
	private readonly string propertyName;

	private readonly string receiverTypeName;

	public string PropertyName => null;

	public string ReceiverTypeName => null;
}
