namespace System.ComponentModel;

internal sealed class ExtendedPropertyDescriptor : PropertyDescriptor
{
	private readonly ReflectPropertyDescriptor extenderInfo;

	private readonly IExtenderProvider provider;

	public override Type ComponentType => null;

	public override bool IsReadOnly => false;

	public override Type PropertyType => null;

	public override string DisplayName => null;

	public ExtendedPropertyDescriptor(ReflectPropertyDescriptor extenderInfo, Type receiverType, IExtenderProvider provider, Attribute[] attributes)
		: base((string)null, (Attribute[])null)
	{
	}

	public override object GetValue(object comp)
	{
		return null;
	}

	public override void SetValue(object component, object value)
	{
	}

	public override bool ShouldSerializeValue(object comp)
	{
		return false;
	}
}
