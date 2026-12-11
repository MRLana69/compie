namespace System.ComponentModel;

public abstract class CustomTypeDescriptor : ICustomTypeDescriptor
{
	private ICustomTypeDescriptor _parent;

	protected CustomTypeDescriptor()
	{
	}

	protected CustomTypeDescriptor(ICustomTypeDescriptor parent)
	{
	}

	public virtual AttributeCollection GetAttributes()
	{
		return null;
	}

	public virtual TypeConverter GetConverter()
	{
		return null;
	}

	public virtual PropertyDescriptorCollection GetProperties()
	{
		return null;
	}

	public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		return null;
	}

	public virtual object GetPropertyOwner(PropertyDescriptor pd)
	{
		return null;
	}
}
