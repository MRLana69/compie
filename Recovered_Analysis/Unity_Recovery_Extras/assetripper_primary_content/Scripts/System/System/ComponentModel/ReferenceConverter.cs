using System.Globalization;

namespace System.ComponentModel;

public class ReferenceConverter : TypeConverter
{
	private static readonly string none;

	private Type type;

	public ReferenceConverter(Type type)
	{
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return false;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return null;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		return null;
	}
}
