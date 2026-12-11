namespace System.ComponentModel;

public sealed class ExtenderProvidedPropertyAttribute : Attribute
{
	private PropertyDescriptor extenderProperty;

	private IExtenderProvider provider;

	private Type receiverType;

	public IExtenderProvider Provider => null;

	public Type ReceiverType => null;

	internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider)
	{
		return null;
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
